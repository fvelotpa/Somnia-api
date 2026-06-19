using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "at_progr", "at_fase", "codditt")]
[Table("TTZZATT")]
public partial class TTZZATT
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// progressivo ZZFASBSEC
    /// </summary>
    [Key]
    public int at_progr { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    [Key]
    public short at_fase { get; set; }

    /// <summary>
    /// cod. distinta base
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string at_coddb { get; set; } = null!;

    /// <summary>
    /// cod. tipo lavorazione
    /// </summary>
    public short at_codlavo { get; set; }

    /// <summary>
    /// identif. riga in  file.mpp
    /// </summary>
    public int at_idproj { get; set; }

    /// <summary>
    /// tempo totale di attrzzaggio previsto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal at_tempattpr { get; set; }

    /// <summary>
    /// tempo totale di esecuzione previsto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal at_tempesepr { get; set; }

    /// <summary>
    /// tempo totale di attrzzaggio disimpegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal at_tempattees { get; set; }

    /// <summary>
    /// tempo totale di esecuzione disimpegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal at_tempesees { get; set; }

    /// <summary>
    /// flag eseguito totalmente (S) o in conto (C)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string at_flevas { get; set; } = null!;

    /// <summary>
    /// data-ora minima di inizio lav. ( da project, corretta)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime at_dtminima { get; set; }

    public int at_suolprogr { get; set; }

    public short at_sufase { get; set; }

    /// <summary>
    /// relazione con fase successiva (FI=finish to start: fine-inizio)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string at_relazsuc { get; set; } = null!;

    /// <summary>
    /// Quantità prevista da lavorare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal at_qtapr { get; set; }

    /// <summary>
    /// Quantità effettiva lavorata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal at_qtaes { get; set; }

    public int at_progrol { get; set; }

    public int at_suprogrol { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime at_datcons { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string at_terzista { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string at_sutipork { get; set; } = null!;

    public short at_suanno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string at_suserie { get; set; } = null!;

    public int at_sunumord { get; set; }

    public int at_suriga { get; set; }

    [Unicode(false)]
    public string? at_note { get; set; }

    /// <summary>
    /// priorità
    /// </summary>
    public short at_prior { get; set; }

    /// <summary>
    /// Codice Ciclo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? at_ciclo { get; set; }

    /// <summary>
    /// Riga del ciclo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal at_cicloriga { get; set; }

    /// <summary>
    /// tempo totale uomo di attrezzaggio previsto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal at_tempattpru { get; set; }

    /// <summary>
    /// n. operai per attrezzaggio previsto
    /// </summary>
    public short at_operattpr { get; set; }

    /// <summary>
    /// tempo totale di attrezzaggio uomo disimpegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal at_tempatteesu { get; set; }

    /// <summary>
    /// n. operai per attrezzaggio disimpegnato
    /// </summary>
    public short at_operattees { get; set; }

    /// <summary>
    /// tempo totale uomo di esecuzione previsto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal at_tempesepru { get; set; }

    /// <summary>
    /// n. operai per esecuzione previsto
    /// </summary>
    public short at_operesepr { get; set; }

    /// <summary>
    /// tempo totale uomo di esecuzione disimpegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal at_tempeseesu { get; set; }

    /// <summary>
    /// n. operai per esecuzione disimpegnato
    /// </summary>
    public short at_operesees { get; set; }
}
