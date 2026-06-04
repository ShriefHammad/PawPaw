using Core.Params;
using Core.Specifications;
using DAL.Models;

namespace BLL.Specifications.Admin
{
    public class Posts_For_Admin_Count_Spec : BaseSpecification<Post>
    {
        public Posts_For_Admin_Count_Spec(Admin_Post_Params @params)
            : base(p =>
                (@params.Include_Deleted || !p.Is_Deleted) &&
                (@params.User_Id == null || p.User_Id == @params.User_Id))
        {
        }
    }
}
