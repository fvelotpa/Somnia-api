using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("ZRD_P_OPLINEA")]
public partial class ZRD_P_OPLINEA
{
    [Key]
    public int ID { get; set; }

    public int? IDDATI { get; set; }

    public int? IDOP { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? NOTE { get; set; }
}
