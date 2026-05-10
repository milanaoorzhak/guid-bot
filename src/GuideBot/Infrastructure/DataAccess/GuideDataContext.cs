using GuideBot.DataAccess.Models;
using LinqToDB;
using LinqToDB.Data;

namespace GuideBot.Infrastructure.DataAccess;

public class GuideDataContext : DataConnection
{
    public ITable<GuideUserModel> GuideUsers => this.GetTable<GuideUserModel>();
    public ITable<AttractionCategoryModel> AttractionCategories => this.GetTable<AttractionCategoryModel>();
    public ITable<AttractionModel> Attractions => this.GetTable<AttractionModel>();
    public ITable<CityInfoModel> CityInfos => this.GetTable<CityInfoModel>();

    public GuideDataContext(string connectionString) : base(ProviderName.PostgreSQL, connectionString)
    {
    }
}
