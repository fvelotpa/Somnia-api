using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ID", "codditt", "IDBudget", "anno", "Mese", "codart", "conto")]
[Table("ZRD_T_BudgetV")]
public partial class ZRD_T_BudgetV
{
    [Key]
    public int ID { get; set; }

    [Key]
    [StringLength(12)]
    public string codditt { get; set; } = null!;

    [Key]
    public int IDBudget { get; set; }

    [Key]
    public int anno { get; set; }

    [Key]
    public int Mese { get; set; }

    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string codart { get; set; } = null!;

    [Key]
    public int conto { get; set; }

    public double? PrezzoU { get; set; }

    public double? Qta { get; set; }

    public double? PercProv { get; set; }

    public double? VProv { get; set; }
}
