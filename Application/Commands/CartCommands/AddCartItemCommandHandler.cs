using BuildingBlocks.Exceptions;
using Domain.Entities.CartEntity;
using Domain.Interfaces.ICart;
using Domain.Interfaces.IProduct;
using MediatR;



namespace Application.Commands.CartCommands;



public sealed class AddCartItemCommandHandler : IRequestHandler<AddCartItemCommand, AddCartItemCommandResult>

{

    private readonly ICartRepository _repo;

    private readonly IProductRepository _products;

    public AddCartItemCommandHandler(ICartRepository repo, IProductRepository products)

    {

        _repo = repo;

        _products = products;

    }



    public async Task<AddCartItemCommandResult> Handle(AddCartItemCommand request, CancellationToken cancellationToken)

    {

        var product = await _products.GetAsync(request.ProductId);

        if (product is null)

        {

            throw new NotFoundException("Product", request.ProductId);

        }



        // Price must be PriceMRP only

        var unitPrice = product.PriceMRP;

        if (unitPrice is null || unitPrice <= 0)

        {

            throw new InvalidOperationException("Product has no valid MRP price to add to cart");

        }



        var name = string.IsNullOrWhiteSpace(product.NameEn) ? (product.Slug ?? "") : product.NameEn;



        var cartItem = CartItem.Create(request.ProductId, name, unitPrice.Value, request.Quantity);

        await _repo.AddItemAsync(request.UserId, cartItem, cancellationToken);

        return new AddCartItemCommandResult(cartItem.Id);

    }

}