using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EcommerceAnalysisAPI
{
  [ApiController]
  [Route("api/[controller]")]
  public class CustomerAnalysisController : ControllerBase
  {
    private static List<Customer> _customers = GenerateCustomers();

    [HttpGet("customers")]
    public ActionResult<List<Customer>> GetCustomers()
    {
      return Ok(_customers);
    }

    [HttpGet("supervised-analysis")]
    public ActionResult<SupervisedAnalysisResult> GetSupervisedAnalysis()
    {
      // Modelo de regresión simple para predecir gasto
      var result = new SupervisedAnalysisResult
      {
        TotalCustomers = _customers.Count,
        AverageSpending = _customers.Average(c => c.TotalSpent),
        SpendingPredictionModel = "Regresión Lineal Múltiple",
        Accuracy = 0.85, // Simulado
        RMSE = 245.6, // Simulado
        R2Score = 0.78, // Simulado
        FeatureImportance = new Dictionary<string, double>
                {
                    { "Edad", 0.35 },
                    { "Frecuencia de Compra", 0.45 },
                    { "Tiempo como Cliente", 0.20 }
                },
        PredictionRules = new List<string>
                {
                    "Clientes de 25-35 años con alta frecuencia: Gasto promedio $8,500",
                    "Clientes >50 años con baja frecuencia: Gasto promedio $3,200",
                    "Clientes nuevos (<6 meses): Gasto promedio $1,800"
                }
      };

      return Ok(result);
    }

    [HttpGet("unsupervised-analysis")]
    public ActionResult<UnsupervisedAnalysisResult> GetUnsupervisedAnalysis()
    {
      // Clustering K-means simulado
      var clusters = PerformClustering();

      var result = new UnsupervisedAnalysisResult
      {
        ClusteringAlgorithm = "K-Means",
        NumberOfClusters = 4,
        Clusters = clusters,
        ClusterInsights = new List<string>
                {
                    "Cluster 1 (VIP): 15% de clientes generan 45% de ingresos",
                    "Cluster 2 (Frecuentes): Compran regularmente, productos de precio medio",
                    "Cluster 3 (Ocasionales): Compras estacionales, sensibles a promociones",
                    "Cluster 4 (Nuevos): Potencial de crecimiento, requieren nurturing"
                },
        RecommendedActions = new Dictionary<string, string>
                {
                    { "VIP", "Programa de lealtad premium, atención personalizada" },
                    { "Frecuentes", "Cross-selling de productos complementarios" },
                    { "Ocasionales", "Campañas promocionales dirigidas" },
                    { "Nuevos", "Onboarding y descuentos de bienvenida" }
                }
      };

      return Ok(result);
    }

    [HttpGet("dashboard-data")]
    public ActionResult<DashboardData> GetDashboardData()
    {
      var clusters = PerformClustering();

      var dashboardData = new DashboardData
      {
        TotalRevenue = _customers.Sum(c => c.TotalSpent),
        TotalCustomers = _customers.Count,
        AverageOrderValue = _customers.Where(c => c.PurchaseFrequency > 0)
                                       .Average(c => c.TotalSpent / c.PurchaseFrequency),
        CustomersBySegment = clusters.ToDictionary(c => c.Name, c => c.Customers.Count),
        RevenueBySegment = clusters.ToDictionary(c => c.Name, c => c.Customers.Sum(cu => cu.TotalSpent)),
        MonthlyTrends = GenerateMonthlyTrends(),
        AgeDistribution = _customers.GroupBy(c => GetAgeGroup(c.Age))
                                    .ToDictionary(g => g.Key, g => g.Count())
      };

      return Ok(dashboardData);
    }

    [HttpPost("predict-spending")]
    public ActionResult<SpendingPrediction> PredictSpending([FromBody] CustomerProfile profile)
    {
      // Modelo de predicción simple basado en reglas
      double predictedSpending = 1000; // Base

      // Ajustes por edad
      if (profile.Age >= 25 && profile.Age <= 35) predictedSpending *= 1.5;
      else if (profile.Age >= 36 && profile.Age <= 50) predictedSpending *= 1.3;
      else if (profile.Age > 50) predictedSpending *= 0.8;

      // Ajustes por frecuencia
      predictedSpending += profile.PurchaseFrequency * 200;

      // Ajustes por tiempo como cliente
      predictedSpending += profile.MonthsAsCustomer * 50;

      var prediction = new SpendingPrediction
      {
        PredictedSpending = Math.Round(predictedSpending, 2),
        Confidence = 0.82,
        Segment = DetermineSegment(predictedSpending),
        Recommendations = GetRecommendations(predictedSpending)
      };

      return Ok(prediction);
    }

    private static List<Customer> GenerateCustomers()
    {
      var random = new Random(42); // Seed fijo para resultados consistentes
      var customers = new List<Customer>();

      for (int i = 1; i <= 1000; i++)
      {
        var age = random.Next(18, 70);
        var monthsAsCustomer = random.Next(1, 60);
        var purchaseFrequency = random.Next(1, 50);

        // Lógica para hacer los datos más realistas
        var baseSpending = random.Next(500, 10000);
        // Reemplaza esta línea en GenerateCustomers():
        // if (age >= 25 && age <= 40 && purchaseFrequency > 20) baseSpending *= 1.5;

        // Por esta línea:
        if (age >= 25 && age <= 40 && purchaseFrequency > 20) baseSpending = (int)(baseSpending * 1.5);

        // Y también, para mantener la coherencia, puedes ajustar la siguiente línea:
        // if (monthsAsCustomer > 24) baseSpending *= (int)1.2;

        // Por esta línea:
        if (monthsAsCustomer > 24) baseSpending = (int)(baseSpending * 1.2);
        if (age >= 25 && age <= 40 && purchaseFrequency > 20) baseSpending *= (int)1.5;
        if (monthsAsCustomer > 24) baseSpending *= (int)1.2;

        customers.Add(new Customer
        {
          Id = i,
          Name = $"Cliente {i}",
          Age = age,
          MonthsAsCustomer = monthsAsCustomer,
          PurchaseFrequency = purchaseFrequency,
          // Reemplaza esta línea en GenerateCustomers():
          // TotalSpent = Math.Round(baseSpending, 2),

          // Por esta línea:
          TotalSpent = Math.Round((double)baseSpending, 2),
          LastPurchaseDate = DateTime.Now.AddDays(-random.Next(1, 365)),
          PreferredCategory = GetRandomCategory(random)
        });
      }

      return customers;
    }

    private static string GetRandomCategory(Random random)
    {
      var categories = new[] { "Electrónicos", "Ropa", "Hogar", "Deportes", "Libros", "Belleza" };
      return categories[random.Next(categories.Length)];
    }

    private static List<CustomerCluster> PerformClustering()
    {
      // Clustering simple basado en gasto y frecuencia
      return new List<CustomerCluster>
            {
                new CustomerCluster
                {
                    Id = 1,
                    Name = "VIP",
                    Description = "Clientes de alto valor",
                    Customers = _customers.Where(c => c.TotalSpent > 7000 && c.PurchaseFrequency > 30).ToList()
                },
                new CustomerCluster
                {
                    Id = 2,
                    Name = "Frecuentes",
                    Description = "Compradores regulares",
                    Customers = _customers.Where(c => c.PurchaseFrequency > 15 && c.TotalSpent <= 7000 && c.TotalSpent > 3000).ToList()
                },
                new CustomerCluster
                {
                    Id = 3,
                    Name = "Ocasionales",
                    Description = "Compradores esporádicos",
                    Customers = _customers.Where(c => c.PurchaseFrequency <= 15 && c.TotalSpent <= 3000 && c.TotalSpent > 1000).ToList()
                },
                new CustomerCluster
                {
                    Id = 4,
                    Name = "Nuevos",
                    Description = "Clientes potenciales",
                    Customers = _customers.Where(c => c.TotalSpent <= 1000 || c.MonthsAsCustomer <= 3).ToList()
                }
            };
    }

    private static Dictionary<string, double> GenerateMonthlyTrends()
    {
      var trends = new Dictionary<string, double>();
      var months = new[] { "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
      var random = new Random(42);

      foreach (var month in months)
      {
        trends[month] = Math.Round(random.NextDouble() * 100000 + 50000, 2);
      }

      return trends;
    }

    private static string GetAgeGroup(int age)
    {
      if (age < 25) return "18-24";
      if (age < 35) return "25-34";
      if (age < 45) return "35-44";
      if (age < 55) return "45-54";
      return "55+";
    }

    private static string DetermineSegment(double spending)
    {
      if (spending > 7000) return "VIP";
      if (spending > 3000) return "Frecuente";
      if (spending > 1000) return "Ocasional";
      return "Nuevo";
    }

    private static List<string> GetRecommendations(double spending)
    {
      if (spending > 7000)
        return new List<string> { "Programa VIP", "Atención prioritaria", "Productos exclusivos" };
      if (spending > 3000)
        return new List<string> { "Cross-selling", "Productos complementarios", "Descuentos por volumen" };
      if (spending > 1000)
        return new List<string> { "Promociones dirigidas", "Email marketing", "Ofertas estacionales" };
      return new List<string> { "Descuento de bienvenida", "Tutorial de productos", "Soporte onboarding" };
    }
  }

  // Modelos de datos
  public class Customer
  {
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public int MonthsAsCustomer { get; set; }
    public int PurchaseFrequency { get; set; }
    public double TotalSpent { get; set; }
    public DateTime LastPurchaseDate { get; set; }
    public string PreferredCategory { get; set; }
  }

  public class CustomerProfile
  {
    public int Age { get; set; }
    public int PurchaseFrequency { get; set; }
    public int MonthsAsCustomer { get; set; }
  }

  public class SpendingPrediction
  {
    public double PredictedSpending { get; set; }
    public double Confidence { get; set; }
    public string Segment { get; set; }
    public List<string> Recommendations { get; set; }
  }

  public class SupervisedAnalysisResult
  {
    public int TotalCustomers { get; set; }
    public double AverageSpending { get; set; }
    public string SpendingPredictionModel { get; set; }
    public double Accuracy { get; set; }
    public double RMSE { get; set; }
    public double R2Score { get; set; }
    public Dictionary<string, double> FeatureImportance { get; set; }
    public List<string> PredictionRules { get; set; }
  }

  public class UnsupervisedAnalysisResult
  {
    public string ClusteringAlgorithm { get; set; }
    public int NumberOfClusters { get; set; }
    public List<CustomerCluster> Clusters { get; set; }
    public List<string> ClusterInsights { get; set; }
    public Dictionary<string, string> RecommendedActions { get; set; }
  }

  public class CustomerCluster
  {
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public List<Customer> Customers { get; set; } = new List<Customer>();
  }

  public class DashboardData
  {
    public double TotalRevenue { get; set; }
    public int TotalCustomers { get; set; }
    public double AverageOrderValue { get; set; }
    public Dictionary<string, int> CustomersBySegment { get; set; }
    public Dictionary<string, double> RevenueBySegment { get; set; }
    public Dictionary<string, double> MonthlyTrends { get; set; }
    public Dictionary<string, int> AgeDistribution { get; set; }
  }

  // Program.cs
  public class Program
  {
    public static void Main(string[] args)
    {
      var builder = WebApplication.CreateBuilder(args);

      // Add services
      builder.Services.AddControllers();
      builder.Services.AddEndpointsApiExplorer();
      builder.Services.AddSwaggerGen();

      // CORS para Angular
      builder.Services.AddCors(options =>
      {
        options.AddPolicy("AllowAngular", policy =>
        {
          policy.WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
      });

      var app = builder.Build();

      // Configure pipeline
      if (app.Environment.IsDevelopment())
      {
        app.UseSwagger();
        app.UseSwaggerUI();
      }

      app.UseCors("AllowAngular");
      app.UseAuthorization();
      app.MapControllers();

      app.Run();
    }
  }
}