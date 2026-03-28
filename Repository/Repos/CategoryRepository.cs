using Cms.Data;
using Lmms.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repos
{
    public class CategoryRepository:BaseRepository<Category>
    {
        public CategoryRepository(AppDBContext context):base(context) 
        {
            
        }
    }
}
