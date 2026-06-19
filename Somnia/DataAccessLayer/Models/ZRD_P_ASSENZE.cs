using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("ZRD_P_ASSENZE")]
public partial class ZRD_P_ASSENZE
{
    [Key]
    public int ID { get; set; }

    public int? IDOP { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DADATA { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ADATA { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? MOTIVAZIONE { get; set; }

    [Unicode(false)]
    public string? NOTE { get; set; }
}
