# TP Microservicios - ASP.NET Core 8

Solución de microservicios para el Trabajo Final de Laboratorio de Aplicaciones Servidor.

## Estructura de la Solución

```
TP-MICROSERVICES.sln
└── Microservices/
    ├── Products/
    │   ├── Product.API          → REST API (puerto 5085)
    │   ├── Product.Application  → Mappings (AutoMapper)
    │   ├── Product.Domain       → Entidades, DTOs, Interfaces
    │   └── Product.Infrastructure → DbContext, Repositorios
    ├── Customer/
    │   ├── Customer.API         → REST API (puerto 5241)
    │   ├── Customer.Application → Mappings (AutoMapper)
    │   ├── Customer.Domain      → Entidades, DTOs, Interfaces
    │   └── Customer.Infrastructure → DbContext, Repositorios
    └── Order/
        ├── Order.API            → REST API (puerto 5024)
        ├── Order.Application    → Mappings (AutoMapper)
        ├── Order.Domain         → Entidades, DTOs, Interfaces
        └── Order.Infrastructure → DbContext, Repositorios
```

## Tecnologías utilizadas

- ASP.NET Core 8 Web API
- Entity Framework Core con InMemory Database
- AutoMapper
- FluentValidation
- Serilog (logs en consola y archivos en `/Logs`)
- Swagger (habilitado siempre)
- Middleware de manejo global de excepciones
- Comunicación HTTP entre microservicios (HttpClient)

## Cómo ejecutar

### Prerequisitos
- Visual Studio 2022
- .NET 8 SDK

### Pasos

1. Abrir `TP-MICROSERVICES.sln` en Visual Studio 2022.
2. Restaurar paquetes NuGet (clic derecho en la solución → "Restore NuGet Packages").
3. Configurar múltiples proyectos de inicio:
   - Clic derecho en la solución → "Set Startup Projects"
   - Seleccionar "Multiple startup projects"
   - Poner en "Start": `Product.API`, `Customer.API`, `Order.API`
4. Presionar F5 o "Start".

### URLs de Swagger

| Microservicio | URL Swagger |
|---|---|
| Product.API | http://localhost:5085/swagger |
| Customer.API | http://localhost:5241/swagger |
| Order.API | http://localhost:5024/swagger |

### Base de datos

Se utiliza **InMemory Database**, por lo que no se requiere ninguna configuración adicional.
Los datos se pierden al reiniciar cada microservicio.

## Flujo de uso

1. Crear un **Customer** en Customer.API (`POST /api/customers`)
2. Crear uno o más **Products** en Product.API (`POST /api/products`)
3. Crear una **Order** en Order.API (`POST /api/orders`) indicando el `customerId` y los productos con su cantidad
4. El Order.API verifica automáticamente el stock disponible y actualiza el inventario en Product.API
