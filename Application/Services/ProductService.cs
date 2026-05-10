using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ProductService:IProductRepository
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProductDto>> GetAllAsync()
        {
            var products = await _repository.GetAllAsync();

            return products.Select(x => new ProductDto
            {
                Id = x.Id,
                ProductName = x.ProductName,
                Quantity = x.Items.FirstOrDefault()?.Quantity ?? 0
            }).ToList();
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return null;

            return new ProductDto
            {
                Id = product.Id,
                ProductName = product.ProductName,
                Quantity = product.Items.FirstOrDefault()?.Quantity ?? 0
            };
        }

        public async Task CreateAsync(CreateProductDto dto)
        {
            var product = new Product
            {
                ProductName = dto.ProductName,
                CreatedBy = "Admin",
                CreatedOn = DateTime.UtcNow,
                Items = new List<Item>
            {
                new Item
                {
                    Quantity = dto.Quantity
                }
            }
            };

            await _repository.AddAsync(product);
            await _repository.SaveChangesAsync();
        }
        public async Task UpdateAsync(int id, CreateProductDto dto)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                throw new Exception("Product not found");

            product.ProductName = dto.ProductName;
            product.ModifiedBy = "Admin";
            product.ModifiedOn = DateTime.UtcNow;

            var item = product.Items.FirstOrDefault();

            if (item != null)
            {
                item.Quantity = dto.Quantity;
            }

            _repository.Update(product);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                throw new Exception("Product not found");

            _repository.Delete(product);
            await _repository.SaveChangesAsync();
        }

        Task<List<Product>> IProductRepository.GetAllAsync()
        {
            return _repository.GetAllAsync();
        }

        Task<Product?> IProductRepository.GetByIdAsync(int id)
        {
            return _repository.GetByIdAsync(id);
        }

        public Task AddAsync(Product product)
        {
            return _repository.AddAsync(product);
        }

        public void Update(Product product)
        {
            _repository.Update(product);
        }

        public void Delete(Product product)
        {
            _repository.Delete(product);
        }

        public Task SaveChangesAsync()
        {
            return _repository.SaveChangesAsync();
        }
    }
}
