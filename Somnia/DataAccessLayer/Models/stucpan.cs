using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Studi di settore : definizione dei campi form
/// </summary>
[PrimaryKey("stp_codstse", "stp_anno", "stp_panindex", "stp_pancom", "stp_ctrltag")]
[Table("stucpan")]
public partial class stucpan
{
    /// <summary>
    /// Cod. studio settore
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string stp_codstse { get; set; } = null!;

    /// <summary>
    /// anno
    /// </summary>
    [Key]
    public short stp_anno { get; set; }

    /// <summary>
    /// N. identif. pannello (1-n = indice del tab) 0=relativa all&apos;intero studio
    /// </summary>
    [Key]
    public short stp_panindex { get; set; }

    /// <summary>
    /// codice pannello comune (macroaree) (blank per pannelli specifici dello studio)
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string stp_pancom { get; set; } = null!;

    /// <summary>
    /// tag attribuito al controllo
    /// </summary>
    [Key]
    [StringLength(32)]
    [Unicode(false)]
    public string stp_ctrltag { get; set; } = null!;

    /// <summary>
    /// tipo di controllo (Textbox, Label, Combobox, Checkbox)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string stp_ctrltipo { get; set; } = null!;

    /// <summary>
    /// coordinata y
    /// </summary>
    public int stp_top { get; set; }

    /// <summary>
    /// coordinata x
    /// </summary>
    public int stp_left { get; set; }

    /// <summary>
    /// larghezza
    /// </summary>
    public int stp_width { get; set; }

    /// <summary>
    /// altezza
    /// </summary>
    public int stp_height { get; set; }

    /// <summary>
    /// testo della label o default per text box
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? stp_caption { get; set; }

    /// <summary>
    /// nome della tabella collegata (es. comuni) solo per i combo
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? stp_tabzoom { get; set; }

    /// <summary>
    /// foreground color
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? stp_fgcolor { get; set; }

    /// <summary>
    /// background color
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? stp_bgcolor { get; set; }

    /// <summary>
    /// stile font
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? stp_fontstyle { get; set; }

    /// <summary>
    /// alteza font
    /// </summary>
    public short stp_fonth { get; set; }

    /// <summary>
    /// allineamento (0=centrato, 2=a sinistra, 4 a destra)
    /// </summary>
    public short stp_alignment { get; set; }

    /// <summary>
    /// contenuto del testo dei combo separato da ;
    /// </summary>
    [Unicode(false)]
    public string? stp_cbitems { get; set; }

    /// <summary>
    /// lungh. max del campo in caratteri
    /// </summary>
    public short stp_maxlenght { get; set; }

    /// <summary>
    /// tipo di dato (A=alfanumerico, N=numerico)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string stp_datatype { get; set; } = null!;

    /// <summary>
    /// Profressivo riferimento riga
    /// </summary>
    public int? stp_progrif { get; set; }

    /// <summary>
    /// Segnala un uso particolare del campo (Es P = percentuale)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? stp_tipocampo { get; set; }
}
