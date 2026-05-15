# FeedOps AI Assistant

A local-first demo project that simulates an AI assistant for a feed / supply-chain company.  
The system reads CSV files, exposes REST endpoints, and answers natural-language questions using Ollama (with a readable Turkish fallback if Ollama is offline).

---

## What It Does

| Area | Endpoint | Description |
|---|---|---|
| Production | `GET /api/production/summary` | Achievement %, factories below target, highest downtime |
| Inventory | `GET /api/inventory/critical` | Critical/warning materials with days remaining |
| Shipment | `GET /api/shipment/delays` | Delayed shipments, affected cities/dealers |
| Quality | `GET /api/quality/warnings` | Warning batches with explanation |
| AI | `POST /api/ai/ask` | Keyword-routed natural language Q&A via Ollama |

---

## How to Run the API

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Steps

```bash
cd FeedOps.Api
dotnet run
```

API will be available at:

| URL | Description |
|---|---|
| `http://localhost:5000/swagger` | Swagger UI |
| `http://localhost:5000/index.html` | Dashboard |
| `http://localhost:5000/api/...` | REST endpoints |

---

## How to Run Ollama

> Optional. If Ollama is not running, the AI endpoint returns a readable Turkish fallback instead of crashing.

### Install Ollama
Download from [ollama.com](https://ollama.com)

### Start and pull model

```bash
ollama serve
ollama pull llama3.1
```

Model name and URL are configurable in `appsettings.json`:

```json
"Ollama": {
  "BaseUrl": "http://localhost:11434",
  "Model": "llama3.1",
  "TimeoutSeconds": 10
}
```

---

## Example API Requests

### GET /api/inventory/critical

```bash
curl http://localhost:5000/api/inventory/critical
```

Response:
```json
{
  "criticalItems": [
    {
      "material": "Soya",
      "currentStockTon": 300,
      "minStockTon": 500,
      "daysRemaining": 3.3,
      "riskLevel": "Critical"
    }
  ],
  "totalCriticalCount": 2
}
```

### POST /api/ai/ask

```bash
curl -X POST http://localhost:5000/api/ai/ask \
  -H "Content-Type: application/json" \
  -d '{"question":"stok durumu nedir"}'
```

```bash
curl -X POST http://localhost:5000/api/ai/ask \
  -H "Content-Type: application/json" \
  -d '{"question":"hangi fabrika hedefte degil"}'
```

```bash
curl -X POST http://localhost:5000/api/ai/ask \
  -H "Content-Type: application/json" \
  -d '{"question":"sevkiyat gecikmesi var mi"}'
```

```bash
curl -X POST http://localhost:5000/api/ai/ask \
  -H "Content-Type: application/json" \
  -d '{"question":"kalite uyarisi var mi"}'
```

---

## Local Architecture

```
┌─────────────────────────────────────────────────┐
│                  Browser / Curl                  │
└───────────────────────┬─────────────────────────┘
                        │ HTTP
┌───────────────────────▼─────────────────────────┐
│           .NET 8 Web API (localhost:5000)         │
│                                                   │
│  Controllers → Services → CsvDataService         │
│                                                   │
│  ┌──────────────┐   ┌───────────────────────┐   │
│  │ Analysis     │   │ AiRoutingService       │   │
│  │ Services     │   │ (keyword routing)      │   │
│  └──────┬───────┘   └──────────┬────────────┘   │
│         │                      │                 │
│  ┌──────▼───────┐   ┌──────────▼────────────┐   │
│  │  Data/       │   │ OllamaService          │   │
│  │  *.csv files │   │ (HTTP → localhost:11434│   │
│  └──────────────┘   └───────────────────────┘   │
└─────────────────────────────────────────────────┘
                        │
               ┌────────▼────────┐
               │  Ollama (local) │
               │  llama3.1       │
               └─────────────────┘
```

---

## AWS Production Mapping

| Local Component | AWS Equivalent |
|---|---|
| `Data/*.csv` files | Amazon S3 (object storage for raw data) |
| .NET Web API | AWS Lambda (serverless) or ECS/EKS (containerized) |
| Ollama (local LLM) | Amazon Bedrock (managed foundation models) |
| Keyword-based AI routing | Amazon Bedrock Agents |
| Application logs | Amazon CloudWatch Logs |
| Future relational data | Amazon RDS (PostgreSQL / MySQL) |
| Future semantic/vector search | Amazon OpenSearch Service |
| Static frontend | Amazon S3 + CloudFront |

---

## Project Structure

```
FeedOps.Api/
├── Controllers/          # Thin HTTP layer
│   ├── ProductionController.cs
│   ├── InventoryController.cs
│   ├── ShipmentController.cs
│   ├── QualityController.cs
│   └── AiController.cs
├── Models/               # CSV records + DTOs
├── Services/             # All business logic
│   ├── CsvDataService.cs
│   ├── ProductionAnalysisService.cs
│   ├── InventoryAnalysisService.cs
│   ├── ShipmentAnalysisService.cs
│   ├── QualityAnalysisService.cs
│   ├── AiRoutingService.cs
│   └── OllamaService.cs
├── Data/                 # CSV files (local data source)
├── wwwroot/              # Static frontend dashboard
│   └── index.html
├── Program.cs
└── appsettings.json
```
