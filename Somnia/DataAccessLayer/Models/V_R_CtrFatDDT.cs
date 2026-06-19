using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_R_CtrFatDDT
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int Conto { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Fat_TpRk { get; set; } = null!;

    public short Fat_Anno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string Fat_Se { get; set; } = null!;

    public int NumFat { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Fat_Riferim { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Fat_UltAgg { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string OperatoreFat { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DDT_UltAgg { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string OperatoreDDT { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string DDT_TpRk { get; set; } = null!;

    public short DDT_Anno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string DDT_Se { get; set; } = null!;

    public int NumDDT { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DDT_Riferim { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datregef { get; set; }
}
