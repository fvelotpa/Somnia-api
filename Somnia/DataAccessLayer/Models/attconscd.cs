using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dettaglio attività consuntivata CS
/// </summary>
[PrimaryKey("acd_codattc", "acd_riga", "codditt")]
[Table("attconscd")]
public partial class attconscd
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod (id) attività consuntivata di commessa
    /// </summary>
    [Key]
    public int acd_codattc { get; set; }

    /// <summary>
    /// riga in chiave (1= manod. 2=chiam 3=km 4=forfaitspese 5=vitto 6=alloggio 7=pedaggio 8=trasp 9=carbur 10 altro1 11 altro2
    /// </summary>
    [Key]
    public short acd_riga { get; set; }

    /// <summary>
    /// Codice id attività prev. di commessa
    /// </summary>
    public int acd_codattp { get; set; }

    /// <summary>
    /// riga att prev (come sopra)
    /// </summary>
    public short acd_rigap { get; set; }

    /// <summary>
    /// id di riga di priana (CA) timesheet o pura C. analitica (non di CG...)
    /// </summary>
    public int acd_paprogr { get; set; }

    /// <summary>
    /// cod. tipo lavoraz. (tablavo esteso) o tabvoci ? o tabtaco ? (in questo caso c&apos;è anche in cract??)
    /// </summary>
    public short acd_codlavo { get; set; }

    /// <summary>
    /// cod. articolo per fatturazione (ev. fatturazione) (? meglio in tabvoci? serve??)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? acd_codart { get; set; }

    /// <summary>
    /// cod. conto di CA (-&gt;anagca) (costo)
    /// </summary>
    public int acd_contoca { get; set; }

    /// <summary>
    /// cod. linea/fam (CA)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string acd_codcfam { get; set; } = null!;

    /// <summary>
    /// Tipo riga O=ore manod. K=rimb. chilometri C=dir. chiamata V=vitto H=alloggio-hotel P=pedaggio T=trasporti F=forfaitspese B=carbur A=altro1 D=altro2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string acd_tiporiga { get; set; } = null!;

    /// <summary>
    /// quant prevista costo  (ore, chilometri) (anche in cract..)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal acd_quant { get; set; }

    /// <summary>
    /// Costo unitario
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal? acd_prezzo { get; set; }

    /// <summary>
    /// Valore costo  previsto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? acd_valore { get; set; }

    /// <summary>
    /// Tipo addebito riga P=a pagamento Q=parzialm a pagam. G=in garanzia  C=compreso nel contratto di vend A=compreso nel contratto di assist. R=compreso nel prepagato D=altro/libero F=in garanzia forn.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string acd_tipoadde { get; set; } = null!;

    /// <summary>
    /// quant prevista da fatturare  (ore, chilometri) (anche in cract..)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal acd_quantfa { get; set; }

    /// <summary>
    /// prezzo unitario da fatturare
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal? acd_prezzofa { get; set; }

    /// <summary>
    /// Valore   previsto da fatturare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? acd_valorefa { get; set; }
}
