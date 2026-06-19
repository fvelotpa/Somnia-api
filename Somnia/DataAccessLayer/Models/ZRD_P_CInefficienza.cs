using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ID", "CODDITT", "CodProdLinea", "Data")]
[Table("ZRD_P_CInefficienza")]
public partial class ZRD_P_CInefficienza
{
    [Key]
    public int ID { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string CODDITT { get; set; } = null!;

    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string CodProdLinea { get; set; } = null!;

    [Key]
    [Column(TypeName = "datetime")]
    public DateTime Data { get; set; }

    public double? V_efficienza { get; set; }

    [Unicode(false)]
    public string? Causa { get; set; }

    [Unicode(false)]
    public string? Azione { get; set; }

    public double? Ore { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? CodInef { get; set; }
}
