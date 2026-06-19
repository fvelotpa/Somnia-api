using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "Data", "CodProdLinea", "Id_Ope")]
[Table("ZRD_P_OreOpLinea")]
public partial class ZRD_P_OreOpLinea
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [Column(TypeName = "datetime")]
    public DateTime Data { get; set; }

    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string CodProdLinea { get; set; } = null!;

    [Key]
    public int Id_Ope { get; set; }

    public double? Ore { get; set; }

    [Column(TypeName = "text")]
    public string? NoteProd { get; set; }
}
