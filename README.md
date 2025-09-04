MicroservicesDemo - ProductService, OrderService, ReportService

Run with:
  docker-compose up --build

Endpoints:
- ProductService: http://localhost:5001/api/products
{"name":"Pizza Margherita","price":29.99}


- OrderService:   http://localhost:5002/api/orders
{"customer":"Jan Kowalski","items":[{"productId":<<PRODUCTID>>,"quantity":2}]}

- ReportService:  http://localhost:5003/api/reports/sales
RabbitMQ UI: http://localhost:15672 (guest/guest)

Notes on migrations:
- This demo uses EnsureCreated() to create DB schema for simplicity.
- For production, run `dotnet ef migrations add Initial` and `dotnet ef database update` per service.
