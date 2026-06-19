using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Definizione controlli in form studi di settore
/// </summary>
[PrimaryKey("stc_codstse", "stc_anno", "stc_panindex", "stc_pancom", "stc_ctrltag")]
[Table("stuctrl")]
public partial class stuctrl
{
    /// <summary>
    /// Cod. studio settore
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string stc_codstse { get; set; } = null!;

    /// <summary>
    /// anno
    /// </summary>
    [Key]
    public short stc_anno { get; set; }

    /// <summary>
    /// N. identif. pannello (1-n = indice del tab) 0=relativa all&apos;intero studio
    /// </summary>
    [Key]
    public short stc_panindex { get; set; }

    /// <summary>
    /// codice pannello comune (macroaree) (blank per pannelli specifici dello studio)
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string stc_pancom { get; set; } = null!;

    /// <summary>
    /// tag attribuito al controllo
    /// </summary>
    [Key]
    [StringLength(32)]
    [Unicode(false)]
    public string stc_ctrltag { get; set; } = null!;

    /// <summary>
    /// tipo di controllo (Textbox, Label, Combobox, Checkbox)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string stc_ctrltipo { get; set; } = null!;

    /// <summary>
    /// coordinata y
    /// </summary>
    public int stc_top { get; set; }

    /// <summary>
    /// coordinata x
    /// </summary>
    public int stc_left { get; set; }

    /// <summary>
    /// larghezza
    /// </summary>
    public int stc_width { get; set; }

    /// <summary>
    /// altezza
    /// </summary>
    public int stc_height { get; set; }

    /// <summary>
    /// testo della label o default per text box
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? stc_caption { get; set; }

    /// <summary>
    /// nome della tabella collegata (es. comuni) solo per i combo
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? stc_tabzoom { get; set; }

    /// <summary>
    /// foreground color
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? stc_fgcolor { get; set; }

    /// <summary>
    /// background color
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? stc_bgcolor { get; set; }

    /// <summary>
    /// stile font
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? stc_fontstyle { get; set; }

    /// <summary>
    /// alteza font
    /// </summary>
    public short stc_fonth { get; set; }

    /// <summary>
    /// allineamento (0=centrato, 2=a sinistra, 4 a destra)
    /// </summary>
    public short stc_alignment { get; set; }

    /// <summary>
    /// contenuto del testo dei combo separato da ;
    /// </summary>
    [Unicode(false)]
    public string? stc_cbitems { get; set; }

    /// <summary>
    /// lungh. max del campo in caratteri
    /// </summary>
    public short stc_maxlenght { get; set; }

    /// <summary>
    /// tipo di dato (A=alfanumerico, N=numerico)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string stc_datatype { get; set; } = null!;

    /// <summary>
    /// Segnala ad esempio se il campo è in manutenzione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? stc_usocampo { get; set; }

    /// <summary>
    /// Segnala un uso particolare del campo (Es P = percentuale)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? stc_tipocampo { get; set; }
}
