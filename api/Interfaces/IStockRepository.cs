using api.models;
using System.Collections.Generic;
using System.Threading.Tasks;
using api.Update.Dtos.Stock;
using api.Helpers;

namespace api.Interfaces
{
    public interface IStockRepository
    {
        Task<List<Stock>> GetAllAsync(QueryObject query);
        Task<Stock?> GetByIdAsync(int id);//FirstOrDefault can be null thats why we use ? int The Stock

        Task<Stock?> GetBySymbolAsync(string symbol);
        
        Task<Stock> CreateAsync(Stock stockModel);

        Task<Stock?> UpdateAsync(int id, UpdateStockRequestDto stockDto);

        Task<Stock?> DeleteAsync(int id);

        Task<bool> StockExist(int id);
    }
}