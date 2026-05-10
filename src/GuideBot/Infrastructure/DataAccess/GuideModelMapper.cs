using GuideBot.DataAccess.Models;
using GuideBot.Entities;

namespace GuideBot.Infrastructure.DataAccess;

internal static class GuideModelMapper
{
    public static GuideUser MapFromModel(GuideUserModel model)
    {
        return new GuideUser(model.TelegramUserId, model.TelegramUserName, (GuideUserRole)model.Role)
        {
            Id = model.Id,
            RegisteredAt = model.RegisteredAt
        };
    }

    public static GuideUserModel MapToModel(GuideUser entity)
    {
        return new GuideUserModel
        {
            Id = entity.Id,
            TelegramUserId = entity.TelegramUserId,
            TelegramUserName = entity.TelegramUserName,
            Role = (int)entity.Role,
            RegisteredAt = entity.RegisteredAt
        };
    }

    public static AttractionCategory MapFromModel(AttractionCategoryModel model)
    {
        return new AttractionCategory
        {
            Id = model.Id,
            Name = model.Name,
            Description = model.Description,
            SortOrder = model.SortOrder
        };
    }

    public static Attraction MapFromModel(AttractionModel model)
    {
        return new Attraction
        {
            Id = model.Id,
            CategoryId = model.CategoryId,
            Name = model.Name,
            ShortDescription = model.ShortDescription,
            FullDescription = model.FullDescription,
            Address = model.Address,
            PhotoUrl = model.PhotoUrl,
            MapUrl = model.MapUrl
        };
    }

    public static CityInfo MapFromModel(CityInfoModel model)
    {
        return new CityInfo
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            MapUrl = model.MapUrl
        };
    }
}
