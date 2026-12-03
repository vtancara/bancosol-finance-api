# BancoSol · Gestión Financiera Personal API

API REST en .NET 10 y PostgreSQL para registrar ingresos en bolivianos (BOB) y dólares (USD) y obtener un balance consolidado.

## Enlaces

| Recurso | URL |
|---|---|
| Repositorio | https://github.com/vtancara/bancosol-finance-api |
| API desplegada | https://api-production-14b9adcb.up.railway.app |
| Swagger | https://api-production-14b9adcb.up.railway.app/swagger |

Sin credenciales: la API es pública (ver decisiones).

## Ejecutar localmente

Requisitos: Docker. Para desarrollo y pruebas, además el SDK de .NET 10.

```bash
# Todo en Docker
docker compose up --build          # http://localhost:8080/swagger

# O solo la BD en Docker y la API con el SDK
docker compose up -d db
dotnet run --project src/BancoSol.Finance.Api

# Pruebas (no necesitan BD, Docker ni internet)
dotnet test
```

Las migraciones se aplican solas al arrancar.

## Endpoints

| CU | Método | Ruta | Respuestas |
|---|---|---|---|
| 1 | POST | `/api/incomes` | 201, 400 |
| 2 | GET | `/api/incomes` | 200 |
| 3 | GET | `/api/incomes/{id}` | 200, 404 |
| 4 | GET | `/api/exchange-rates/usd-bob` | 200, 503 |
| 5 | GET | `/api/reports/balance?from=&to=&currency=` | 200, 400, 503 |
| 6 | GET | `/swagger` | UI interactiva |

```bash
curl -X POST http://localhost:8080/api/incomes -H 'Content-Type: application/json' \
  -d '{"amount":5000,"description":"Sueldo de diciembre","receivedAt":"2025-12-01","source":"sueldo","currency":"BOB"}'

curl 'http://localhost:8080/api/reports/balance?from=2025-12-01&to=2025-12-31&currency=BOB'
```

## Arquitectura

```
src/
  Domain          entidades, moneda, BalanceCalculator (función pura)
  Application     casos de uso, DTOs, interfaces (no conoce HTTP ni SQL)
  Infrastructure  EF Core + PostgreSQL, cliente HexaRate
  Api             controllers, Swagger, manejo de errores
tests/            las 3 verificaciones del caso de uso 7
```

El cálculo del balance no depende de BD ni de red, por lo que se prueba de forma determinista.

## Decisiones

| Tema | Decisión | Motivo |
|---|---|---|
| Autenticación | No hay | No se pide; se puede añadir `user_id` después |
| Identificador | `BIGINT IDENTITY` | Los escenarios hablan de "#42" y "#999" |
| Montos | `decimal` / `NUMERIC(18,2)`, > 0, máx. 2 decimales | Precisión monetaria |
| Monedas | Solo `BOB` y `USD` exactos | "Cualquier otra cosa" se rechaza |
| Origen | Texto libre, se guarda en minúsculas | La lista es abierta ("etc.") |
| Rango de fechas | Inclusivo; `from > to` → 400 | "Del 1 al 31" incluye ambos |
| Redondeo | Solo el total, 2 decimales, mitad hacia arriba | No acumula error |
| Tipo de cambio | Se consulta a HexaRate en cada uso | Es la tasa actual, como pide el enunciado |
| HexaRate caído | Responde 503 | No calcular con una tasa desactualizada |
| Sin conversión | No se consulta HexaRate | Menos dependencia externa |
| Errores | Problem Details (RFC 7807) | Fácil de consumir |
| Historial | Sin paginación | El enunciado pide "todos" |
| Migraciones | Al arrancar | Suficiente con una sola instancia |

## Notas sobre el enunciado

- **Verificación 2:** indica que Bs. 3000 + USD 100 a 6.92 da 5692 BOB, pero el resultado es **3692 BOB**. El 5692 corresponde al ejemplo 1 del CU 5, que incluye además Bs. 2000.
- **Tipo de cambio:** el 6.92 es ilustrativo; HexaRate devuelve otro valor (11.935 el 2026-12-03). Las pruebas usan la tasa fija 6.92.

## Mejoras futuras

Autenticación por usuario, paginación y caché del tipo de cambio.
