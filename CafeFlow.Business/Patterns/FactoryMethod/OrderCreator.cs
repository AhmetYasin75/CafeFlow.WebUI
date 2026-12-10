using CafeFlow.Business.Models;
using CafeFlow.Business.Patterns.Decorator;
using CafeFlow.Business.Patterns.Strategy;
using CafeFlow.Business.Services;
using CafeFlow.Entity.Entities;

namespace CafeFlow.Business.Patterns.FactoryMethod
{
    // FACTORY METHOD deseni: Sipariş üreticilerin ortak ana sınıfı (Creator).
    // Ortak işleri burada yapar: müşteri, satırlar, fiyat (Decorator), ücret (Strategy).
    // Kanala özgü kısmı (adres / masa) alt sınıflar ApplyChannelRulesAsync'te yapar.
    public abstract class OrderCreator
    {
        private readonly IProductService _productService;

        protected OrderCreator(IProductService productService)
        {
            _productService = productService;
        }

        // Siparişi (henüz veritabanına kaydetmeden) hazırlar.
        public async Task<Order> CreateAsync(OrderRequest request)
        {
            // 1) Müşteri (üyelik yok; sipariş sırasında girdiği bilgilerle oluşur)
            var customer = new Customer
            {
                FullName = request.FullName.Trim(),
                Phone = request.Phone.Trim(),
                Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim()
            };

            // 2) Siparişin ana kaydı
            var order = new Order
            {
                // Okunabilir, tekrar etme ihtimali çok düşük numara (örn. CF-3F9A1C)
                OrderNumber = "CF-" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant(),
                OrderType = request.OrderType,
                Customer = customer,
                Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim()
            };

            // 3) Satırlar: fiyat DB'den, Decorator zinciriyle sunucuda hesaplanır
            foreach (var line in request.Lines)
            {
                var product = await _productService.GetByIdAsync(line.ProductId)
                    ?? throw new InvalidOperationException("Ürün bulunamadı.");

                var price = ProductPriceCalculator.Build(
                    product, line.SizeId, line.MilkId, line.ShotId, line.SyrupId);

                // Açıklama "Latte, Büyük Boy, Yulaf Sütü" biçiminde; baştaki ürün adını
                // çıkarıp sadece seçenekleri saklıyoruz.
                var secenekler = price.GetDescription()[product.Name.Length..].TrimStart(',', ' ');

                // Aynı ürünün farklı özelleştirmeleri ayrı satır olarak kaydedilir (case şartı)
                order.OrderDetails.Add(new OrderDetail
                {
                    ProductId = product.Id,
                    ProductName = product.Name,          // o günkü ad (snapshot)
                    SelectedOptions = secenekler.Length == 0 ? null : secenekler,
                    UnitPrice = price.GetPrice(),        // o günkü fiyat (snapshot)
                    Quantity = line.Quantity,
                    LineTotal = price.GetPrice() * line.Quantity
                });
            }

            // 4) Tutarlar: ara toplam + kanala göre ücret (Strategy)
            order.Subtotal = order.OrderDetails.Sum(d => d.LineTotal);
            order.DeliveryFee = FeeStrategySelector.Select(order.OrderType).CalculateFee(order.Subtotal);
            order.TotalAmount = order.Subtotal + order.DeliveryFee;

            // 5) Kanala özgü kısım: alt sınıf doldurur
            await ApplyChannelRulesAsync(order, customer, request);

            return order;
        }

        // Alt sınıfların yazacağı "fabrika metodu": her kanal kendi kuralını uygular.
        protected abstract Task ApplyChannelRulesAsync(Order order, Customer customer, OrderRequest request);
    }
}