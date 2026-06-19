using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tm_numdoc", "tm_anno", "tm_serie", "tm_tipork", "codditt")]
[Table("Z_R_TESTDOC")]
public partial class Z_R_TESTDOC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int tm_conto { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tm_tipork { get; set; } = null!;

    [Key]
    public short tm_anno { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tm_serie { get; set; } = null!;

    [Key]
    public int tm_numdoc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tm_datdoc { get; set; }

    public int tm_conto2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tm_riferim { get; set; }

    public short tm_tipobf { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_flfatt { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tm_alffat { get; set; } = null!;

    public int tm_numfat { get; set; }

    public short tm_codpaga { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tm_datapag { get; set; }

    public short tm_codagen { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tm_codport { get; set; }

    public short tm_listino { get; set; }

    public short tm_controp { get; set; }

    public double tm_scont1 { get; set; }

    public double tm_scont2 { get; set; }

    public double tm_scopag { get; set; }

    public short tm_magaz { get; set; }

    public short tm_magaz2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_flprov { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal tm_impprov { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totprov { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totdoc { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_pagato { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_abbuono { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totomag { get; set; }

    public short tm_codese { get; set; }

    public int tm_coddest { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totdocv { get; set; }

    [Column(TypeName = "text")]
    public string? tm_note { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totmerce { get; set; }

    [Column(TypeName = "money")]
    public decimal tm_totlordov { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tm_flevas { get; set; } = null!;
}
