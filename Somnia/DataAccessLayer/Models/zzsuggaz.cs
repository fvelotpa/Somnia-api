using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("zzsuggaz")]
[Index("tts_codart", "tts_codmaga1", "tts_datcons1", Name = "zzsuggaz_tti_keysec")]
public partial class zzsuggaz
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int instid { get; set; }

    [Key]
    public int tts_progr { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string tts_codart { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string tts_unmis { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tts_colli1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tts_colli2 { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string tts_ump { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tts_quant1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tts_quant2 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tts_datcons1 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tts_datcons2 { get; set; }

    public short tts_codmaga1 { get; set; }

    public short tts_codmaga2 { get; set; }

    public int tts_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string tts_subcommeca { get; set; } = null!;

    /// <summary>
    /// AO=anticipa ordine, PO=posticipa ordine, CO = cancella ordine RQ = riduci quantità
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string tts_tiposugg { get; set; } = null!;

    [Unicode(false)]
    public string? tts_testo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tts_tipork { get; set; } = null!;

    public int tts_anno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? tts_serie { get; set; }

    public int tts_numord { get; set; }

    public int tts_riga { get; set; }

    public int tts_progrol { get; set; }

    /// <summary>
    /// Descr.  taglia del codart &apos; ----------------da qui in poi rel 13
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tts_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia del codart
    /// </summary>
    public short tts_tcindtagl { get; set; }

    public short tts_fase { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? tts_note { get; set; }

    /// <summary>
    /// trattato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tts_trattato { get; set; } = null!;

    /// <summary>
    /// data ult. agg. ordine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tts_ultagg { get; set; }

    /// <summary>
    /// Cod. stabilimento
    /// </summary>
    public short tts_codstab { get; set; }
}
