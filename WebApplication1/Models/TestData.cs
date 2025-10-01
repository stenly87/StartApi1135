using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace WebApplication1.Models
{
    // DTO - data transfer object
    public class TestData
    {
        public string ValueString { get; set; } = "salfnalf";
        public int ValueInt { get; set; } = 1;
    }
}
