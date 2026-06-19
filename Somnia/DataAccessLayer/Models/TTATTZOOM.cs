using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "at_riga", "at_fase", "at_tipork", "at_anno", "at_serie", "at_numord")]
[Table("TTATTZOOM")]
public partial class TTATTZOOM
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// riga ordine di lavoraz.
    /// </summary>
    [Key]
    public int at_riga { get; set; }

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

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string at_tipork { get; set; } = null!;

    [Key]
    public short at_anno { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string at_serie { get; set; } = null!;

    [Key]
    public int at_numord { get; set; }

    public int at_suriga { get; set; }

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

    [Column(TypeName = "datetime")]
    public DateTime at_datcons { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string at_terzista { get; set; } = null!;

    public int at_suolprogr { get; set; }

    /// <summary>
    /// Note su riga
    /// </summary>
    [Unicode(false)]
    public string? at_note { get; set; }

    /// <summary>
    /// priorità
    /// </summary>
    public short at_prior { get; set; }
}
