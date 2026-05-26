using ShopAdminService.Models.DtoModel;

namespace ShopAdminService.Repositoreis.SubRep
{
    public interface ISub
    {
        Task<IResult> addSub(SubDto tesxt);
        Task<IResult> updateSub(Guid SubId, SubDto text);
        Task<ICollection<GetSubDto>> GetSubList();

    }
}
