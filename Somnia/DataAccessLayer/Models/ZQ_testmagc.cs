using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZQ_testmagc")]
public partial class ZQ_testmagc
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tm_tipork { get; set; } = null!;

    public short tm_anno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_serie { get; set; } = null!;

    public int tm_numdoc { get; set; }

    public short tm_ccontr_1 { get; set; }

    public short tm_ccontr_2 { get; set; }

    public short tm_ccontr_3 { get; set; }

    public short tm_ccontr_4 { get; set; }

    public short tm_ccontr_5 { get; set; }

    public short tm_ccontr_6 { get; set; }

    public short tm_ccontr_7 { get; set; }

    public short tm_ccontr_8 { get; set; }

    public short tm_ccontr_9 { get; set; }

    public short tm_ccontr_10 { get; set; }

    public short tm_ccontr_11 { get; set; }

    public short tm_ccontr_12 { get; set; }

    public short tm_ccontr_13 { get; set; }

    public short tm_ccontr_14 { get; set; }

    public short tm_ccontr_15 { get; set; }

    public short tm_ccontr_16 { get; set; }

    public short tm_ccontr_17 { get; set; }

    public short tm_ccontr_18 { get; set; }

    public short tm_ccontr_19 { get; set; }

    public short tm_ccontr_20 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_1 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_3 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_4 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_5 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_6 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_7 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_8 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_9 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_10 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_11 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_12 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_13 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_14 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_15 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_16 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_17 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_18 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_19 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcont_20 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_1 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_2 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_3 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_4 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_5 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_6 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_7 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_8 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_9 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_10 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_11 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_12 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_13 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_14 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_15 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_16 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_17 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_18 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_19 { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_impcontv_20 { get; set; }
}
