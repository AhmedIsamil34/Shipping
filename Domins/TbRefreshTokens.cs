//using DAL.UserModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Domins;


public class
TbRefreshTokens : BaseTable
{
    public string Token { get; set; }

    public DateTime ExpiresAt { get; set; }

    public string UserId { get; set; }

    //public ApplicationUser User { get; set; }
}