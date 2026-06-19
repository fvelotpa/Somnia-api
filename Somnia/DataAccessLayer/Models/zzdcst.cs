using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tts_conto", "codditt")]
[Table("zzdcst")]
public partial class zzdcst
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// (in EIALCF : se 1 , totali clienti, se 2 = totali fornitori)
    /// </summary>
    [Key]
    public int tts_conto { get; set; }

    /// <summary>
    /// (in EIALCF : Operazioni imponibili
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tts_saldocont { get; set; }

    /// <summary>
    /// (in EIALCF : Imposat efferente
    /// 
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tts_rdindist { get; set; }

    /// <summary>
    /// (in EIALCF : operazioni non imponibili
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tts_rbrischio { get; set; }

    /// <summary>
    /// (in EIALCF : Operazioni esenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tts_rischiopr { get; set; }

    /// <summary>
    /// (in EIALCF : operazioni con Iva non esposta in fattura
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tts_fattnonc { get; set; }

    /// <summary>
    /// (in EIALCF : operazioni impon, per n.a. e norte variaz. relat. ad operazioni anni precedenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tts_bolledaf { get; set; }

    /// <summary>
    /// (in EIALCF : imposta afferente, per n.a. e norte variaz. relat. ad operazioni anni precedenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tts_orddaev { get; set; }

    /// <summary>
    /// (in EIALCF : operazioni non impon, per n.a. e norte variaz. relat. ad operazioni anni precedenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tts_rischiotot { get; set; }

    /// <summary>
    /// (in EIALCF : operazioni esenti, per n.a. e norte variaz. relat. ad operazioni anni precedenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tts_sforam { get; set; }

    /// <summary>
    /// (in EIALCF : operazioni con Iva non esposta in fattura, per n.a. e norte variaz. relat. ad operazioni anni precedenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tts_rdscadute { get; set; }

    [Column(TypeName = "money")]
    public decimal tts_impinsol12 { get; set; }

    [Column(TypeName = "money")]
    public decimal tts_impinsoles { get; set; }

    [Column(TypeName = "money")]
    public decimal tts_fatttot { get; set; }

    /// <summary>
    /// (in EIALCF : riga spuntata in griglia (= controllata)
    /// </summary>
    public int tts_ninsol12 { get; set; }

    /// <summary>
    /// (in EIALCF : partita iva non esatta
    /// </summary>
    public int tts_ninsoles { get; set; }

    public int tts_tmpagam { get; set; }

    public int tts_tmritard { get; set; }
}
