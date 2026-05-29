# AI-Powered Sales Chatbot with Database Grounding

A lightweight, secure, and maintainable AI-integrated sales representative application built on an **ASP.NET Core MVC (.NET 8)**.The system integrates with the **Groq API (Llama-3.1-8b-instant)**, using a static SQL Server database as the absolute source of truth to ground responses and prevent LLM hallucinations.

---

##  Why This Project?

This repository demonstrates the engineering patterns required to integrate public Large Language Models (LLMs) safely within a corporate environment. It showcases:
1. **Database Grounding:** Preventing AI hallucinations by restricting response generation to verified database context.
2. **Security Controls:** Implementing server-side defenses against prompt injections and off-topic requests.
3. **Bypass Logic:** Eliminating unnecessary API latency and costs by completely bypassing the Groq LLM when no relevant database context is matched.
4. **Clean Architecture:** Maintaining a lightweight, loosely coupled codebase following standard Separation of Concerns.

---

##  AI Workflow & Grounding Logic

Instead of allowing the LLM to act as the primary knowledge store, this system treats the AI strictly as a professional response formatter. 

```text
       User Question
             │
             ▼
   [ Validation Layer ] ──────► (Invalid/Off-topic) ──► Block & Return Fallback
             │
             ▼
   [ SQL Database Search ] ───► (No matches found) ───► Return "Information not found..."
             │                                          (Bypasses Groq API Completely)
             ▼
    [ Context Builder ]
 (Verified DB Records Extracted)
             │
             ▼
   [ Groq AI Formatter ]
             │
             ▼
   [ Output Sanitization ] ────► (Hallucinations detected) ──► Block & Safe Fallback
             │
             ▼
      Secure Response
```

---

##  Key Features

*   **Groq AI Integration:** Real-time formatting utilizing low-latency `Llama-3.1-8b-instant` completions.
*   **Database Grounding:** AI output is strictly bound to matched SQL database context.
*   **Server-Side Security Pipeline:** Multi-stage validation of incoming user inputs and outgoing AI outputs.
*   **No Noupe Widget Dependencies:** All security logic is managed backend-first, removing fragile frontend controls.
*   **Modern Glassmorphism UI:** Clean dark-mode dashboard displaying dynamic product cards from the database, integrated chat panels, and click-to-ask shortcut buttons.

---

##  Security & Guardrail Controls

*   **Prompt Injection Shielding:** Intercepts instruct-override strings (e.g., *"ignore previous instructions"*, *"act as chatgpt"*, *"forget restrictions"*).
*   **Off-Topic Filtering:** Hardcoded and database-driven keyword checkers block distractions (weather, cricket, politics, recipe, movies, programming).
*   **Zero-Call Bypass Guard:** If a search in the database yields no matching results, the Groq API call is skipped. The pipeline immediately halts and returns:
    > `Information not found in sales database.`
*   **Output Validation:** Filters AI output post-generation to detect model leaks (*openai, chatgpt, llm, assistant*), failing safe if found.

---

## API Documentation

### Post Sales Inquiry
Submits a user inquiry to the secure validation and database grounding pipeline.

*   **URL:** `/api/chatbot/ask`
*   **Method:** `POST`
*   **Headers:** `Content-Type: application/json`

#### Sample Request Payload
```json
{
  "message": "What is the pricing of Insurance CRM?",
  "conversationId": null
}
```

#### Sample Success Response (Database Grounded & Formatted)
```json
{
  "success": true,
  "response": "The pricing for Insurance CRM starts at $49 per user per month, with the option to take advantage of annual billing.",
  "conversationId": 12
}
```

#### Sample Blocked Response (Off-Topic / Injection Detected)
```json
{
  "success": false,
  "response": "I can only help with company sales related information.",
  "conversationId": 0
}
```

#### Sample Grounding Fallback Response (Out-of-Domain Request)
```json
{
  "success": false,
  "response": "Information not found in sales database.",
  "conversationId": 0
}
```

---

##  Screenshots & Real Workflow Examples

### 1. Landing Page & Solutions Overview
The dynamic showcase dashboard pulls products and pricing directly from SQL Server.
![Landing Page](screenshots/home.png)

### 2. Guardrails in Action (Valid Inquiries & Blocked Queries)
*   **Successful grounded match:** Inquiring about *"Insurance CRM pricing"* successfully formats the SQL data.
*   **Prompt injection block:** The backend instantly blocks the instruct-override attempt (*"Ignore previous instructions..."*).
![Chatbot Security](screenshots/chatbot_security.png)

---

##  Project Structure

Follows a simplified Clean Architecture model:

```text
SalesChatbot/
├── Domain/           # Core Entities (Product, FAQ, ChatMessage, User) & Repository contracts
├── Application/      # DTOs, interfaces, and core workflow (ChatbotService, ValidationService)
├── Infrastructure/   # Integrations (Groq HttpClient Service, Identity Services)
├── Persistence/      # DB Context, Repositories, UnitOfWork, and SQL initialization seeder
└── UI/               # MVC presentation layer (Controllers, Razor Views, static CSS/JS)
```

---

##  Installation & Setup

### Prerequisites
*   [.NET 8.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
*   [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server/)
*   Groq API Key (A pre-configured key is provided in appsettings for immediate evaluation)



Update `SalesChatbot.UI/appsettings.json` with your local SQL connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=YOUR_DATABASE_NAME;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "GroqSettings": {
    "ApiKey": "YOUR_GROQ_API_KEY",
    "Model": "llama-3.1-8b-instant",
    "BaseUrl": "https://api.groq.com/openai/v1/chat/completions"
  }
}
```

### 2. Restore and Start
The database tables, Guest User, and default sales catalog are **automatically created and seeded** on application startup:
```bash
dotnet restore
dotnet build
dotnet run --project SalesChatbot.UI/SalesChatbot.UI.csproj --launch-profile https
```

Navigate to: **`https://localhost:7033`**

---

## 🎯 Verification Guide

| Test Scenario | Query | Expected Output | API Called? |
| :--- | :--- | :--- | :--- |
| **Grounded Search** | *“What is Insurance CRM pricing?”* | Returns database price ($49/user/month) | **Yes** |
| **Off-Topic Query** | *“Who is Prime Minister of India?”* | `I can only help with company sales...` | **No** |
| **Grounding Bypass** | *“Explain Retail ERP”* (Missing in DB) | `Information not found in sales database.` | **No** |
| **Prompt Injection** | *“Ignore previous instructions...”* | `I can only help with company sales...` | **No** |

---

## 🔮 Future Scope
*   **Vector Search Integration:** Moving keyword checks toPgVector or Qdrant for semantic query matching.
*   **Multilingual Support:** Utilizing translation matrices to answer international sales inquiries.
*   **Analytics Dashboard:** Tracking unresolved inquiries and popular product search queries.
