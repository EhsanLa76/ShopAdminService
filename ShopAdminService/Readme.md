# Shop Admin Service — ASP.NET Core Web API (Microservices)

This repository contains a **.NET (ASP.NET Core) Web API** built using a **microservices architecture** and **SQL Server** as the database.

The system is designed so that a user can create **Products** only after the required base entities are created in the correct order.

---

## Tech Stack
- **ASP.NET Core Web API**
- **Microservices Architecture**
- **SQL Server**
- (Optional) Docker / Docker Compose (if used in your environment)

---

## Prerequisites
- .NET SDK 8
- SQL Server instance local
- Proper connection strings / environment variables configured

---

## Important: Data Creation Order (Required)
Due to **foreign key constraints** and entity relationships, you must create entities in the following order to avoid errors such as:

> `SqlException: The INSERT statement conflicted with the FOREIGN KEY constraint ...`

### Correct workflow
1. **Sub** (sub-group / sub-category root)
2. **Category** (depends on Sub)
3. **Property** (depends on Category)
4. **Product** (depends on Category + selected Property values)

If this order is not respected, inserts may fail because the referenced parent record does not exist yet.

---

## Recommended Workflow (Step-by-step)

### 1) Create a Sub
Create a `Sub` first. Categories will be created under a Sub.

- **Endpoint:** `POST /api/subs`
- **Example request:**
```json
{
  "name": "Sub Name"
}
