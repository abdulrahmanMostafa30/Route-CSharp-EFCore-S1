using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_CSharp_EFCore_S1.Models
{
    public class Topic
    {
        [Key]
        public int ID { get; set; }

        [MaxLength(50)]
        public string Top_Name { get; set; }
    }
}
