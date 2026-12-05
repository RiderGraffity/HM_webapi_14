using System;
using System.Collections.Generic;
using HM_webapi_7.Model;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using HM_webapi_7.ModelDto;
namespace HM_webapi_7.ServicesInterfaces.Db
{
    public class DbServis : IDbServis
    {
        private readonly ProductsDbContext _DbContext;
        private readonly IMapper _mapper;
        private readonly ILogger<DbServis> _logger;


        public DbServis(ProductsDbContext dbContext, IMapper mapper, ILogger<DbServis> logger)
        {
            _DbContext = dbContext;
            _mapper = mapper;
            this._logger = logger;
        }

        public List<ProductEntity> GetProducts()
        {
                var products = _DbContext.Products.ToList();    
                var productImages = _DbContext.ProductImages.ToList();

                foreach (var product in products)
                {
                    foreach (var productImage in productImages)
                    {
                        if (productImage.ProductId == product.Id)
                        {
                            product.Images.Add(productImage);
                            break;
                        }
                    }
                }
            _logger.LogInformation("Retrieved products from the database.");
            return products;
        }

        public bool AddProduct(ProductEntityDto product)
        {
            var res = _mapper.Map<ProductEntity>(product); 
            _DbContext.Products.Add(res);
                _DbContext.SaveChanges();
            _logger.LogInformation($"Added product with ID {res.Id} to the database.");
            return true;
        }

        public bool UpdateProduct(UpdateProductDto product)
        {
                var existingProduct = _DbContext.Products.Find(product.Id);
                if (existingProduct == null)
                {
                _logger.LogWarning($"Product with ID {product.Id} not found for update.");
                return false;
                }
                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.Price = product.Price;
                existingProduct.Quantity = product.Quantity;
                _DbContext.SaveChanges();
            _logger.LogInformation($"Updated product with ID {product.Id} in the database.");
            return true;
        }

        public bool DeleteProduct(Guid productId)
        {
                var product = _DbContext.Products.Find(productId);
                if (product == null)
                {
                _logger.LogWarning($"Product with ID {productId} not found for deletion.");
                return false;
                }
                _DbContext.Products.Remove(product);
                _DbContext.SaveChanges();
            _logger.LogInformation($"Deleted product with ID {productId} from the database.");
            return true;
        }


        public bool AddProductImage(ProductImageEntityDto productImage)
        {
                _DbContext.ProductImages.Add(_mapper.Map<ProductImageEntity>(productImage));
                _DbContext.SaveChanges();
            _logger.LogInformation($"Added product image for product ID {productImage.ProductId} to the database.");
            return true;
        }
        public bool DeleteProductImage(Guid productId)
        {
            var productImage = _DbContext.ProductImages
                .FirstOrDefault(x => x.ProductId == productId);

            if (productImage == null)
            {
                _logger.LogWarning(
                    "Product image for ProductId {ProductId} not found.",
                    productId
                );
                return false;
            }

            _DbContext.ProductImages.Remove(productImage);
            _DbContext.SaveChanges();

            _logger.LogInformation(
                "Deleted image for ProductId {ProductId}.",
                productId
            );

            return true;
        }


        public UserEntity AddUser(string username, string passwordHash)
        {
            var userEntity = new UserEntity(username, passwordHash);
            _DbContext.Users.Add(userEntity);
            _DbContext.SaveChanges();
            _logger.LogInformation($"Added user with username {username} to the database.");
            return userEntity;
        }

        public UserEntity? GetUserByUsername(string username)
        {
            var normalized = username.ToLower();
            return _DbContext.Users.FirstOrDefault(x => x.Username.ToLower() == normalized);
        }

        public bool FillUserProfile(Guid userId, FillProfileDto profile)
        {
            var user = _DbContext.Users.Find(userId);
            if (user == null)
            {
                _logger.LogWarning($"User with ID {userId} not found for profile update.");
                return false;
            }

            user.FullName = profile.FullName.Trim();
            user.BirthDate = profile.BirthDate;
            _DbContext.SaveChanges();
            _logger.LogInformation($"Updated profile of user with ID {userId}.");
            return true;
        }

        public bool DeleteUser(Guid userId)
        {
            var user = _DbContext.Users.Find(userId);
            if (user == null)
            {
                _logger.LogWarning($"User with ID {userId} not found for deletion.");
                return false;
            }

            _DbContext.Users.Remove(user);
            _DbContext.SaveChanges();
            _logger.LogInformation($"Deleted user with ID {userId} from the database.");
            return true;
        }
    }
}