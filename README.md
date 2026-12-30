# DocuScan

DocuScan is a Web API that processes document images (.jpg, .jpeg, .png).
It reads the text with OCR, extracts key information with AI
(company, date, total, summary) and saves the result in a database.

## Technologies

- ASP.NET Core (.NET 10)
- Entity Framework Core
- PostgreSQL
- Tesseract OCR (English)
- Google Gemini

## Getting Started

1. Install the .NET 10 SDK and PostgreSQL.
2. Add these values to user secrets:
   - `ConnectionStrings:DefaultConnection`
   - `Gemini:ApiKey`
3. Apply the existing EF Core migrations to the database.
4. Run the project.

## Endpoints

| Method | Route | Description |
|---|---|---|
| POST | /api/document | Upload and process a document (max 10 MB) |
| GET | /api/document | Get all documents |
| GET | /api/document/{id} | Get a document by id |

## Planned

- PDF support