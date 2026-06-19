using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "vi_rico", "vi_totpl", "vi_coddira")]
[Table("TTVARIRAP")]
public partial class TTVARIRAP
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// R=ricavo; C=costo
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string vi_rico { get; set; } = null!;

    /// <summary>
    /// entra nel calcolo del valore della produzione lorda (solo i valori fino al 13 ci entrano) (nella prod. netta ci entrano tutti)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string vi_totpl { get; set; } = null!;

    /// <summary>
    /// cod voce irap
    /// </summary>
    [Key]
    public short vi_coddira { get; set; }

    /// <summary>
    /// Descrizione elemento
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? vi_desdira { get; set; }

    /// <summary>
    /// Valore contabile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal vi_valcont { get; set; }

    /// <summary>
    /// variaz. in aumento
    /// </summary>
    [Column(TypeName = "money")]
    public decimal vi_varaum { get; set; }

    /// <summary>
    /// variaz. in diminuz.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal vi_vardim { get; set; }

    /// <summary>
    /// valore IRAP riconosciuto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal vi_valirap { get; set; }
}
