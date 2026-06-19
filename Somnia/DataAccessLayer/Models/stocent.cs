using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "st_progr", "st_codcent")]
[Table("stocent")]
public partial class stocent
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. progressivo
    /// </summary>
    [Key]
    public int st_progr { get; set; }

    /// <summary>
    /// cod. centro di lavoro
    /// </summary>
    [Key]
    public short st_codcent { get; set; }

    public short st_codlavo { get; set; }

    /// <summary>
    /// costo orario manodopera (std)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal st_pagaora { get; set; }

    /// <summary>
    /// costo orario macchina (std)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal st_cmacora { get; set; }

    /// <summary>
    /// costo orario manodopera attrezzaggio (std)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal st_pagaoratt { get; set; }

    /// <summary>
    /// costo orario macchina attrezzaggio (std)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal st_cmacoratt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime st_dtini { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime st_dtfin { get; set; }
}
