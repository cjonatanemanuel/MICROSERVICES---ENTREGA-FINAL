using FluentValidation;
using Order.Domain.Models.DTOs;

namespace Order.API.Validations;

public class CreateOrderDtoValidator : AbstractValidator<CreateOrderDto>
{
    public CreateOrderDtoValidator()
    {
        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("El ID del cliente debe ser mayor a 0.");

        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("El nombre del cliente es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre del cliente no puede superar los 100 caracteres.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("La orden debe contener al menos un producto.");

        RuleForEach(x => x.Items).SetValidator(new OrderItemRequestDtoValidator());
    }
}

public class OrderItemRequestDtoValidator : AbstractValidator<OrderItemRequestDto>
{
    public OrderItemRequestDtoValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("El ID del producto debe ser mayor a 0.");

        RuleFor(x => x.QuantityRequested)
            .GreaterThan(0).WithMessage("La cantidad solicitada debe ser mayor a 0.");
    }
}
