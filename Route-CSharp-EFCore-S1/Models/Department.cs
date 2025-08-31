using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_CSharp_EFCore_S1.Models
{
    public class Department
    {
        [Key]
        public int ID { get; set; }

        [MaxLength(50)]
        public string Dept_Name { get; set; }

        public string Location { get; set; }
    }
}
