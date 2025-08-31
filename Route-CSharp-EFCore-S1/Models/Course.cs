using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_CSharp_EFCore_S1.Models
{
    public class Course
    {
        [Key]
        public int ID { get; set; }

        [MaxLength(50)]
        public string Crs_Name { get; set; }

        public int Duration { get; set; }

        public int Top_Id { get; set; }
    }
}
