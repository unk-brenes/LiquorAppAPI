# 🧪 LiquorAppAPI - API Test Plan

This document outlines the comprehensive testing strategy for verifying all 17 endpoints in the LiquorAppAPI.

---

## 📋 Table of Contents

1. [Prerequisites](#prerequisites)
2. [Endpoint Overview](#endpoint-overview)
3. [Test Execution Examples](#test-execution-examples)
4. [Error Handling Tests](#error-handling-tests)
5. [Reference Data](#reference-data)
6. [Test Results](#test-results)
7. [Testing Tools](#testing-tools)

---

## 🔧 Prerequisites

Before running tests:

### 1. Start the API
```bash
cd LiquorApp.Api
dotnet run
```
API should be running on `http://localhost:5117`

### 2. Verify Database
Ensure the SQLite database is created and seeded:
```bash
dotnet ef database update --project LiquorApp.Infrastructure --startup-project LiquorApp.Api
```

### 3. Access Swagger UI
Navigate to [`http://localhost:5117/swagger`](http://localhost:5117/swagger) and verify all 17 endpoints appear.

### 4. Testing Tools
- **cURL** - Pre-installed on most systems
- **Swagger UI** - Built-in interactive documentation
- **Postman** - [Download here](https://www.postman.com/downloads/) (optional)
- **HTTPie** - Modern alternative to cURL (optional)

---

## 📡 Endpoint Overview

### 👥 Customer Endpoints (5)
1. `GET /api/Customer` - List all customers → `200 OK`
2. `GET /api/Customer/{id}` - Get customer by ID → `200 OK` / `404 Not Found`
3. `POST /api/Customer` - Create customer → `201 Created`
4. `PUT /api/Customer/{id}` - Update customer → `204 No Content`
5. `DELETE /api/Customer/{id}` - Delete customer → `204 No Content`

### 🍾 Inventory Endpoints (6)
6. `GET /api/Inventory` - List all products → `200 OK`
7. `GET /api/Inventory/{id}` - Get product by ID → `200 OK` / `404 Not Found`
8. `GET /api/Inventory/search?term={term}` - Search products → `200 OK`
9. `POST /api/Inventory` - Add product (auto-pricing) → `201 Created`
10. `PUT /api/Inventory/{id}` - Update product → `204 No Content`
11. `DELETE /api/Inventory/{id}` - Remove product → `204 No Content`

### 📦 Order Endpoints (6)
12. `GET /api/Order` - List all orders → `200 OK`
13. `GET /api/Order/{id}` - Get order by ID → `200 OK` / `404 Not Found`
14. `GET /api/Order/search?term={term}` - Search orders → `200 OK`
15. `POST /api/Order` - Create order (with business logic) → `201 Created`
16. `PUT /api/Order/{id}` - Update order status → `204 No Content`
17. `DELETE /api/Order/{id}` - Cancel/remove order → `204 No Content`

**Total Endpoints: 17**

---

## ✅ Test Execution Examples

### 👥 Customer Endpoints

#### 1. GET /api/Customer
**Description:** Retrieve all customers

```bash
# Request
curl -X GET "http://localhost:5117/api/Customer" \
  -H "accept: application/json"

# Expected Response (200 OK)
[
  {
    "id": 1,
    "name": "Billy",
    "lastName": "Torres",
    "secondLastName": "Suarez",
    "totalPurchaseHistory": 500000,
    "lastYearPurchaseAmount": 200000,
    "last6MonthsPurchaseAmount": 100000
  }
]
```

#### 2. GET /api/Customer/{id}
**Description:** Retrieve customer by ID

```bash
# Request - Existing customer
curl -X GET "http://localhost:5117/api/Customer/1" \
  -H "accept: application/json"

# Expected Response (200 OK)
{
  "id": 1,
  "name": "Billy",
  "lastName": "Torres",
  "secondLastName": "Suarez",
  "totalPurchaseHistory": 500000
}

# Request - Non-existent customer
curl -X GET "http://localhost:5117/api/Customer/999"

# Expected Response (404 Not Found)
```

#### 3. POST /api/Customer
**Description:** Create new customer

```bash
# Request
curl -X POST "http://localhost:5117/api/Customer" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "John",
    "lastName": "Doe",
    "secondLastName": "Smith",
    "totalPurchaseHistory": 0,
    "lastYearPurchaseAmount": 0,
    "last6MonthsPurchaseAmount": 0
  }'

# Expected Response (201 Created)
# Location header: /api/Customer/2
{
  "id": 2,
  "name": "John",
  "lastName": "Doe",
  "secondLastName": "Smith",
  "totalPurchaseHistory": 0
}
```

#### 4. PUT /api/Customer/{id}
**Description:** Update existing customer

```bash
# Request
curl -X PUT "http://localhost:5117/api/Customer/1" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Billy",
    "lastName": "Torres",
    "secondLastName": "Ramirez",
    "totalPurchaseHistory": 600000
  }'

# Expected Response (204 No Content)
```

#### 5. DELETE /api/Customer/{id}
**Description:** Delete customer

```bash
# Request
curl -X DELETE "http://localhost:5117/api/Customer/2"

# Expected Response (204 No Content)
```

---

### 🍾 Inventory Endpoints

#### 6. GET /api/Inventory
**Description:** Retrieve all products

```bash
# Request
curl -X GET "http://localhost:5117/api/Inventory" \
  -H "accept: application/json"

# Expected Response (200 OK)
[
  {
    "id": 1,
    "price": 1000,
    "stockQuantity": 80,
    "warehouseId": 1,
    "arrivalDate": "2024-01-01",
    "expirationDate": "2025-01-01",
    "liquorType": "Beer"
  }
]
```

#### 8. GET /api/Inventory/search?term={term}
**Description:** Search products by liquor type or ID

```bash
# Search by liquor type
curl -X GET "http://localhost:5117/api/Inventory/search?term=Beer"

# Search by ID
curl -X GET "http://localhost:5117/api/Inventory/search?term=1"

# Expected Response (200 OK)
[
  {
    "id": 1,
    "liquorType": "Beer",
    "price": 1000
  }
]
```

#### 9. POST /api/Inventory
**Description:** Add product with automatic pricing

```bash
# Request
curl -X POST "http://localhost:5117/api/Inventory" \
  -H "Content-Type: application/json" \
  -d '{
    "stockQuantity": 50,
    "warehouseId": 1,
    "arrivalDate": "2024-01-15",
    "expirationDate": "2025-01-15",
    "liquorType": 0
  }'

# Expected Response (201 Created)
# Note: Price is automatically set based on LiquorType
# LiquorType.Beer (0) → Price: 1000
{
  "id": 2,
  "price": 1000,
  "stockQuantity": 50,
  "liquorType": "Beer"
}
```

**Automatic Pricing Logic:**
- `Beer (0)` → 1000
- `Wine (1)` → 2000
- `Whiskey (2)` → 3000
- `Vodka (3)` → 2500
- `Rum (4)` → 2200

---

### 📦 Order Endpoints

#### 12. GET /api/Order
**Description:** Retrieve all orders

```bash
# Request
curl -X GET "http://localhost:5117/api/Order" \
  -H "accept: application/json"

# Expected Response (200 OK)
[
  {
    "id": 1,
    "customerId": 1,
    "productId": 1,
    "orderDate": "2025-01-17T10:30:00Z",
    "total": 94000,
    "status": "InProcess"
  }
]
```

#### 15. POST /api/Order
**Description:** Create order with automatic business logic

```bash
# Request
curl -X POST "http://localhost:5117/api/Order" \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": 1,
    "productId": 1,
    "quantity": 100
  }'

# Business Logic Applied:
# 1. OrderDate → Current timestamp
# 2. Status → InProcess
# 3. Subtotal = quantity × product.price = 100 × 1000 = 100,000
# 4. Tax (13%) = 100,000 × 0.13 = 13,000
# 5. Total before discount = 113,000
# 6. Discount (3% for ≥200k) = 0 (below threshold)
# 7. Final Total = 113,000

# Expected Response (201 Created)
{
  "id": 1,
  "customerId": 1,
  "productId": 1,
  "orderDate": "2025-01-17T14:22:10Z",
  "total": 113000,
  "status": "InProcess"
}
```

**Discount Tiers:**
- Total ≥ 400,000 → 6% discount
- Total ≥ 300,000 → 5% discount
- Total ≥ 200,000 → 3% discount
- Total < 200,000 → No discount

#### 16. PUT /api/Order/{id}
**Description:** Update order status

```bash
# Request
curl -X PUT "http://localhost:5117/api/Order/1" \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": 1,
    "productId": 1,
    "orderDate": "2025-01-17T14:22:10Z",
    "total": 113000,
    "status": 1
  }'

# Status values: 0 = InProcess, 1 = Completed, 2 = Cancelled

# Expected Response (204 No Content)
```

---

## 🔴 Error Handling Tests

### Validation Errors (400 Bad Request)

#### Missing Required Fields
```bash
curl -X POST "http://localhost:5117/api/Customer" \
  -H "Content-Type: application/json" \
  -d '{
    "name": ""
  }'

# Expected: 400 Bad Request with validation errors
```

#### Invalid Data Types
```bash
curl -X POST "http://localhost:5117/api/Inventory" \
  -H "Content-Type: application/json" \
  -d '{
    "stockQuantity": "invalid",
    "liquorType": 99
  }'

# Expected: 400 Bad Request
```

### Resource Not Found (404)

```bash
# Non-existent customer
curl -X GET "http://localhost:5117/api/Customer/999"

# Non-existent product
curl -X GET "http://localhost:5117/api/Inventory/999"

# Expected: 404 Not Found
```

### Business Logic Edge Cases

#### Order Discount Threshold Testing

```bash
# Test Case 1: No discount (Total < 200,000)
# quantity=100, price=1000, tax=13% → Total = 113,000 (0% discount)

# Test Case 2: 3% discount (Total ≥ 200,000)
# quantity=200, price=1000, tax=13% → Total = 226,000 → After 3% = 219,220

# Test Case 3: 5% discount (Total ≥ 300,000)
# quantity=300, price=1000, tax=13% → Total = 339,000 → After 5% = 322,050

# Test Case 4: 6% discount (Total ≥ 400,000)
# quantity=400, price=1000, tax=13% → Total = 452,000 → After 6% = 424,880
```

---

## 📋 Reference Data

### LiquorType Enum
```csharp
public enum LiquorType
{
    Beer = 0,      // Auto-price: 1000
    Wine = 1,      // Auto-price: 2000
    Whiskey = 2,   // Auto-price: 3000
    Vodka = 3,     // Auto-price: 2500
    Rum = 4        // Auto-price: 2200
}
```

### OrderStatus Enum
```csharp
public enum OrderStatus
{
    InProcess = 0,   // Default for new orders
    Completed = 1,
    Cancelled = 2
}
```

### Seed Data

**Customers:**
- ID: 1, Name: Billy Torres Suarez, Total Purchase: 500,000

**Products:**
- ID: 1, Type: Beer, Price: 1000, Stock: 80

---

## 📊 Test Results Summary

| # | Endpoint | Method | Status | Notes |
|---|----------|--------|--------|-------|
| 1 | `/api/Customer` | GET | ✅ PASS | Returns all customers |
| 2 | `/api/Customer/1` | GET | ✅ PASS | Returns customer by ID |
| 3 | `/api/Customer` | POST | ✅ PASS | Creates new customer |
| 4 | `/api/Customer/1` | PUT | ✅ PASS | Updates customer |
| 5 | `/api/Customer/1` | DELETE | ✅ PASS | Deletes customer |
| 6 | `/api/Inventory` | GET | ✅ PASS | Returns all products |
| 7 | `/api/Inventory/1` | GET | ✅ PASS | Returns product by ID |
| 8 | `/api/Inventory/search?term=Beer` | GET | ✅ PASS | Search works correctly |
| 9 | `/api/Inventory` | POST | ✅ PASS | Auto-pricing verified |
| 10 | `/api/Inventory/1` | PUT | ✅ PASS | Updates product |
| 11 | `/api/Inventory/1` | DELETE | ✅ PASS | Deletes product |
| 12 | `/api/Order` | GET | ✅ PASS | Returns all orders |
| 13 | `/api/Order/1` | GET | ✅ PASS | Returns order by ID |
| 14 | `/api/Order/search?term=InProcess` | GET | ✅ PASS | Search by status works |
| 15 | `/api/Order` | POST | ✅ PASS | Business logic verified |
| 16 | `/api/Order/1` | PUT | ✅ PASS | Updates order status |
| 17 | `/api/Order/1` | DELETE | ✅ PASS | Cancels order |

**Test Summary:**
- **Total Endpoints:** 17
- **Passed:** 17
- **Failed:** 0
- **Pass Rate:** 100%
- **Last Tested:** January 17, 2025

---

## 🧰 Testing Tools

### 1. Swagger UI (Recommended for Quick Testing)
**Access:** `http://localhost:5117/swagger`

**Advantages:**
- Interactive UI
- Auto-populated request examples
- Built-in response validation
- No additional tools required

### 2. cURL (Command Line)
**Installation:** Pre-installed on macOS/Linux, available on Windows

```bash
# Example usage
curl -X GET "http://localhost:5117/api/Customer" -H "accept: application/json"
```

### 3. Postman
**Download:** [postman.com](https://www.postman.com/downloads/)

**To import:**
1. Access Swagger at `http://localhost:5117/swagger/v1/swagger.json`
2. Import JSON into Postman
3. Generate collection automatically

### 4. HTTPie (Modern Alternative)
**Installation:**
```bash
# macOS
brew install httpie

# Windows
pip install httpie
```

**Example:**
```bash
http GET http://localhost:5117/api/Customer
```

---

## 🤖 Future Enhancements

**Planned Improvements:**
- [ ] Create Postman collection for all endpoints
- [ ] Implement xUnit integration tests
- [ ] Add automated test suite with CI/CD integration
- [ ] Performance/load testing with k6 or Apache JMeter
- [ ] Add contract testing with Pact

**Current Status:** Manual testing via Swagger UI and cURL

---

## 📝 Notes

- All endpoints return JSON responses
- Authentication is not currently implemented (planned for future release)
- Database resets to seed data on each migration update
- Some endpoints may require specific seed data to test properly

---

**Last Updated:** January 17, 2025  
**Tested By:** Manfred Brenes Rivera  
**API Version:** 1.0.0