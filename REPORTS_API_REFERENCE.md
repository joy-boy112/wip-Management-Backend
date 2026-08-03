# Reports API Reference

## Base URL
```
GET/POST /api/Reports
```

---

## Endpoints

### 1. Get Transaction Reports
Retrieve transaction-level reports with complete details about check-ins and check-outs.

**Endpoint:**
```http
GET /api/Reports/transactions
```

**Authentication:** Required (Admin role)

**Query Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| dateFrom | DateTime (ISO 8601) | No | Filter from date (UTC) |
| dateTo | DateTime (ISO 8601) | No | Filter to date (UTC) |
| productId | int | No | Filter by product ID |
| employeeId | int | No | Filter by employee ID |
| warehouseId | int | No | Filter by warehouse ID |
| rackId | int | No | Filter by rack ID |
| transactionType | string | No | Filter by type: "CheckIn", "CheckOut" |
| pageNumber | int | No | Page number (default: 1) |
| pageSize | int | No | Records per page (default: 100) |

**Response:** `200 OK`
```json
{
  "data": [
	{
	  "transactionId": 1,
	  "dateTime": "2026-07-28T10:30:00Z",
	  "employeeName": "John Doe",
	  "employeeCode": "EMP001",
	  "productName": "Widget A",
	  "productCode": "PROD001",
	  "warehouse": "Main Warehouse",
	  "rackCode": "RACK-01",
	  "transactionType": "CheckIn",
	  "quantity": 50,
	  "status": "Completed"
	}
  ],
  "totalCount": 150,
  "pageNumber": 1,
  "pageSize": 100,
  "totalPages": 2
}
```

**Example Requests:**
```bash
# Get all transactions from last 7 days
GET /api/Reports/transactions?dateFrom=2026-07-21&dateTo=2026-07-28

# Get check-outs only for a specific product
GET /api/Reports/transactions?productId=1&transactionType=CheckOut

# Get transactions from a specific warehouse with pagination
GET /api/Reports/transactions?warehouseId=2&pageNumber=1&pageSize=50

# Get transactions for a specific employee
GET /api/Reports/transactions?employeeId=3&pageNumber=1
```

---

### 2. Get Dashboard Statistics
Retrieve comprehensive dashboard metrics including totals, inventory status, and low stock alerts.

**Endpoint:**
```http
GET /api/Reports/dashboard
```

**Authentication:** Required (Admin role)

**Query Parameters:** None

**Response:** `200 OK`
```json
{
  "totalProducts": 45,
  "totalCheckIns": 1250,
  "totalCheckOuts": 980,
  "approvedCheckOuts": 850,
  "pendingCheckOuts": 100,
  "rejectedCheckOuts": 30,
  "currentInventoryQuantity": 5420,
  "warehouseUtilizationPercentage": 72.5,
  "warehousesCount": 3,
  "racksCount": 15,
  "employeesCount": 28,
  "lowStockProducts": [
	{
	  "productId": 5,
	  "productCode": "PROD005",
	  "productName": "Critical Component",
	  "currentQuantity": 8,
	  "thresholdQuantity": 10
	}
  ]
}
```

**Example Request:**
```bash
GET /api/Reports/dashboard
```

---

### 3. Get Chart Data
Retrieve chart data for various visualizations including product movement, trends, and distribution.

**Endpoint:**
```http
GET /api/Reports/charts
```

**Authentication:** Required (Admin role)

**Query Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| dateFrom | DateTime (ISO 8601) | No | Filter from date (UTC) |
| dateTo | DateTime (ISO 8601) | No | Filter to date (UTC) |

**Response:** `200 OK`
```json
{
  "productWiseMovement": [
	{
	  "productCode": "PROD001",
	  "productName": "Widget A",
	  "checkInQuantity": 500,
	  "checkOutQuantity": 350,
	  "netMovement": 150
	}
  ],
  "inventoryTrend": [
	{
	  "date": "2026-07-28",
	  "checkInQuantity": 150,
	  "checkOutQuantity": 120,
	  "netChange": 30
	}
  ],
  "warehouseDistribution": [
	{
	  "warehouseName": "Main Warehouse",
	  "totalQuantity": 3500,
	  "unitCount": 280,
	  "capacity": 400,
	  "utilizationPercentage": 70.0
	}
  ],
  "topMovingProducts": [
	{
	  "productCode": "PROD001",
	  "productName": "Widget A",
	  "totalMovement": 850,
	  "checkInCount": 500,
	  "checkOutCount": 350
	}
  ]
}
```

**Example Requests:**
```bash
# Get chart data for last 30 days
GET /api/Reports/charts?dateFrom=2026-06-28&dateTo=2026-07-28

# Get chart data for current month
GET /api/Reports/charts?dateFrom=2026-07-01&dateTo=2026-07-31
```

---

### 4. Export Transactions to Excel
Export transaction reports to Excel format (CSV with Excel-compatible formatting).

**Endpoint:**
```http
POST /api/Reports/export/excel
```

**Authentication:** Required (Admin role)

**Request Body:**
```json
{
  "dateFrom": "2026-07-21",
  "dateTo": "2026-07-28",
  "productId": null,
  "employeeId": null,
  "warehouseId": null,
  "rackId": null,
  "transactionType": null,
  "reportType": "Transactions"
}
```

**Response:** `200 OK`
- Content-Type: `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet`
- File: `Report_20260728_143000.xlsx`

**Fields Exported:**
- Transaction ID
- Date & Time
- Employee Code
- Employee Name
- Product Code
- Product Name
- Warehouse
- Rack
- Transaction Type
- Quantity
- Status

**Example Request:**
```bash
curl -X POST https://api.example.com/api/Reports/export/excel \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
	"dateFrom": "2026-07-21",
	"dateTo": "2026-07-28",
	"reportType": "Transactions"
  }' \
  -o report.xlsx
```

---

### 5. Export Dashboard to Excel
Export dashboard statistics to Excel format with summary and low stock sheets.

**Endpoint:**
```http
POST /api/Reports/export/excel
```

**Authentication:** Required (Admin role)

**Request Body:**
```json
{
  "reportType": "Dashboard"
}
```

**Response:** `200 OK`
- Content-Type: `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet`
- File: `Report_20260728_143000.xlsx`

**Sheets Included:**
1. **Summary** - All dashboard metrics
2. **Low Stock Products** - Products below threshold (if any)

---

### 6. Export Transactions to PDF
Export transaction reports to PDF format with formatted table layout.

**Endpoint:**
```http
POST /api/Reports/export/pdf
```

**Authentication:** Required (Admin role)

**Request Body:**
```json
{
  "dateFrom": "2026-07-21",
  "dateTo": "2026-07-28",
  "productId": null,
  "employeeId": null,
  "warehouseId": null,
  "rackId": null,
  "transactionType": null,
  "reportType": "Transactions"
}
```

**Response:** `200 OK`
- Content-Type: `application/pdf`
- File: `Report_20260728_143000.pdf`

---

### 7. Export Dashboard to PDF
Export dashboard statistics to PDF format with formatted tables.

**Endpoint:**
```http
POST /api/Reports/export/pdf
```

**Authentication:** Required (Admin role)

**Request Body:**
```json
{
  "reportType": "Dashboard"
}
```

**Response:** `200 OK`
- Content-Type: `application/pdf`
- File: `Report_20260728_143000.pdf`

**Sections Included:**
- Summary Statistics
- Low Stock Products (if any)

---

### 8. Create Saved Report (Original)
Create and save a report with custom JSON payload.

**Endpoint:**
```http
POST /api/Reports
```

**Authentication:** Required (Admin role)

**Request Body:**
```json
{
  "title": "Monthly Report - July 2026",
  "jsonPayload": "{\"data\": \"...\"}",
  "generatedByEmployeeId": 1
}
```

**Response:** `201 Created`
```json
{
  "reportId": 1,
  "title": "Monthly Report - July 2026",
  "jsonPayload": "{\"data\": \"...\"}",
  "createdAt": "2026-07-28T14:30:00Z",
  "generatedByEmployeeId": 1
}
```

---

### 9. Get All Saved Reports (Original)
Retrieve all previously saved reports.

**Endpoint:**
```http
GET /api/Reports
```

**Authentication:** Required (Admin role)

**Response:** `200 OK`
```json
[
  {
	"reportId": 1,
	"title": "Monthly Report - July 2026",
	"jsonPayload": "{\"data\": \"...\"}",
	"createdAt": "2026-07-28T14:30:00Z",
	"generatedByEmployeeId": 1
  }
]
```

---

### 10. Get Report by ID (Original)
Retrieve a specific saved report.

**Endpoint:**
```http
GET /api/Reports/{id}
```

**Authentication:** Required (Admin role)

**Path Parameters:**
| Parameter | Type | Description |
|-----------|------|-------------|
| id | int | Report ID |

**Response:** `200 OK`
```json
{
  "reportId": 1,
  "title": "Monthly Report - July 2026",
  "jsonPayload": "{\"data\": \"...\"}",
  "createdAt": "2026-07-28T14:30:00Z",
  "generatedByEmployeeId": 1
}
```

**Error Responses:**
- `404 Not Found` - Report not found or deleted

---

## Error Responses

### 400 Bad Request
```json
{
  "message": "Invalid request parameters"
}
```

### 401 Unauthorized
```json
{
  "message": "Missing or invalid authorization token"
}
```

### 403 Forbidden
```json
{
  "message": "User does not have Admin role"
}
```

### 404 Not Found
```json
{
  "message": "Resource not found"
}
```

### 500 Internal Server Error
```json
{
  "message": "An error occurred while processing your request",
  "details": "Error details for debugging"
}
```

### 501 Not Implemented
```json
{
  "message": "Excel export requires EPPlus package to be installed. Install via: dotnet add package EPPlus"
}
```

---

## Authentication

All endpoints require Bearer token authentication:

```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Required Role:** Admin

---

## Rate Limiting

No rate limiting currently implemented. Consider adding for production.

---

## Pagination

Transaction endpoints support pagination:

- **pageNumber** (default: 1) - Starting page
- **pageSize** (default: 100) - Records per page

Response includes:
- `totalCount` - Total records matching filter
- `totalPages` - Calculated total pages
- `pageNumber` - Current page
- `pageSize` - Records per page

---

## Date Format

All dates use ISO 8601 format with UTC timezone:
```
2026-07-28T14:30:00Z
```

---

## Export File Naming

Exported files use timestamp naming:
```
Report_YYYYMMDD_HHmmss.xlsx
Report_YYYYMMDD_HHmmss.pdf
```

Example:
```
Report_20260728_143000.xlsx
```

---

## Best Practices

### 1. Use Pagination for Large Datasets
```bash
# Good - Get 50 records at a time
GET /api/Reports/transactions?pageSize=50&pageNumber=1

# Less efficient - No limit (may timeout)
GET /api/Reports/transactions
```

### 2. Filter Data Before Export
```bash
# Good - Filter before exporting
POST /api/Reports/export/excel
{
  "dateFrom": "2026-07-01",
  "dateTo": "2026-07-31",
  "warehouseId": 1
}

# Less efficient - Export everything
POST /api/Reports/export/excel
{
  "reportType": "Transactions"
}
```

### 3. Use Specific Date Ranges
```bash
# Good - Specific 7-day range
GET /api/Reports/transactions?dateFrom=2026-07-21&dateTo=2026-07-28

# Less efficient - Entire history
GET /api/Reports/transactions
```

### 4. Handle Large Exports
For large datasets (>10,000 records):
1. Export in chunks using date ranges
2. Combine offline if needed
3. Use API pagination (pageSize=1000)

---

## Field Descriptions

### TransactionReportDetailDto
- **transactionId** - Unique transaction identifier
- **dateTime** - Date and time of transaction (UTC)
- **employeeName** - Employee who performed transaction
- **employeeCode** - Employee code/ID
- **productName** - Name of the product
- **productCode** - SKU/code of the product
- **warehouse** - Warehouse where transaction occurred
- **rackCode** - Specific rack location
- **transactionType** - "CheckIn" or "CheckOut"
- **quantity** - Number of units in transaction
- **status** - Transaction status (Completed/Approved/Pending/Rejected)

### DashboardStatisticsDto
- **totalProducts** - Count of all products
- **totalCheckIns** - Total check-in transactions
- **totalCheckOuts** - Total check-out transactions
- **approvedCheckOuts** - Approved check-out count
- **pendingCheckOuts** - Pending check-out count
- **rejectedCheckOuts** - Rejected check-out count
- **currentInventoryQuantity** - Total units in inventory
- **warehouseUtilizationPercentage** - Space used percentage (0-100)
- **warehousesCount** - Number of active warehouses
- **racksCount** - Number of active racks
- **employeesCount** - Number of active employees
- **lowStockProducts** - List of products below threshold

---

## Filter Combinations

Valid filter combinations for transactions:

| Filters | Purpose |
|---------|---------|
| dateFrom, dateTo | Date range analysis |
| productId | Single product analysis |
| employeeId | Employee performance |
| warehouseId | Warehouse activity |
| warehouseId + rackId | Specific location activity |
| transactionType | CheckIn-only or CheckOut-only |
| dateFrom + transactionType | Time-bound transaction type |

---

## Performance Considerations

- **Pagination**: Always paginate large result sets
- **Filtering**: Use specific filters to reduce data volume
- **Date Ranges**: Limit to reasonable time periods (30-90 days)
- **Exports**: Large exports (>50,000 records) may take time

---

## Future Enhancements

- [ ] Advanced filtering with saved filters
- [ ] Email report delivery
- [ ] Scheduled report generation
- [ ] Custom report builder
- [ ] Real-time alerting on low stock
- [ ] Multi-format export (CSV, TSV, JSON)
- [ ] Report caching for performance
- [ ] Audit trail for report access
