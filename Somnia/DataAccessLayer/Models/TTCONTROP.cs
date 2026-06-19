using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "TT_RIGA", "codditt")]
[Table("TTCONTROP")]
public partial class TTCONTROP
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public short TT_RIGA { get; set; }

    public int TT_CONTO { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string TT_ALFPAR { get; set; } = null!;

    public int TT_NUMPAR { get; set; }

    public short TT_ANNPAR { get; set; }

    [Column(TypeName = "money")]
    public decimal TT_IMPORTO { get; set; }

    [Column(TypeName = "money")]
    public decimal TT_IMPVAL { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? TT_DESCR { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string TT_PARTITE { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string TT_SCADEN { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string TT_FLCI { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal TT_DARE { get; set; }

    [Column(TypeName = "money")]
    public decimal TT_AVERE { get; set; }

    [Column(TypeName = "money")]
    public decimal TT_DAREVAL { get; set; }

    [Column(TypeName = "money")]
    public decimal TT_AVEREVAL { get; set; }

    /// <summary>
    /// Data valuta finanziaria
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime TT_dtvaluta { get; set; }

    /// <summary>
    /// Dalla Data competenza econom.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime TT_datini { get; set; }

    /// <summary>
    /// Alla Data competenza econom.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime TT_datfin { get; set; }

    /// <summary>
    /// Spunta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string TT_spunta { get; set; } = null!;

    /// <summary>
    /// Chiusura estratto conto bancario (N/R/S/Y/Z)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string TT_chiusecb { get; set; } = null!;

    /// <summary>
    /// accetta periodo/date compet
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string TT_accperi { get; set; } = null!;

    /// <summary>
    /// decod. conto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? TT_descr1 { get; set; }

    /// <summary>
    /// riga della impostazione causale (=cod. mov. base)
    /// </summary>
    public short TT_csriga { get; set; }

    /// <summary>
    /// Tipo mov. incassi/pagamenti (0=non int 1=Reg.inc.+ 2=reg.inc- 3=reg.pagam.+ 4=reg.pagam.-)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string TT_movincp { get; set; } = null!;

    /// <summary>
    /// Tipo mov. in registro cron. (0=non int 1=Cassa 2=banca 3=terzi/cassa 4=terzi/banca 5=Reddito 6=Cassa a banca)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string TT_movcron { get; set; } = null!;

    /// <summary>
    /// Descr. per L.G. e partitari
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? TT_descauc { get; set; }

    /// <summary>
    /// Codice per studi di settore
    /// </summary>
    public short TT_codstsa { get; set; }

    /// <summary>
    /// Tipo operatività (0=1 volta, 2=fino a residuo uguale a 0, 3=fino a richeista cambio sequenza)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string TT_tipoop { get; set; } = null!;

    /// <summary>
    /// Automatismo composiz. descr. supp. (0=nessuno, 1=data e n. documento 2= data ndoc e descr. 1.a controp 3=desc. 1.a controp.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string TT_autdescau { get; set; } = null!;

    /// <summary>
    /// Automatismo proposta importo (0=nessuno, 11-30 totalizzatori relativi 1=tot imponibile 2=tot imposta 3=seq. precedente 4=iva detr. 5 =iva indetr. 6=impon.detr. 7=impon.non detr.)
    /// </summary>
    public short TT_autimp { get; set; }

    /// <summary>
    /// incrementa totalizzatore  (0=nessuno, 11-30 totalizzatori relativi .)
    /// </summary>
    public short TT_incrtot1 { get; set; }

    /// <summary>
    /// incrementa totalizzatore  (0=nessuno, 11-30 totalizzatori relativi .)
    /// </summary>
    public short TT_incrtot2 { get; set; }

    /// <summary>
    /// Automatismo proposta contropartita (0=nessuno,  &gt;0 = riga precedente (del cod. mov. base) -1 = prima riga -2=riga precedente)
    /// </summary>
    public short TT_autcontr { get; set; }

    /// <summary>
    /// Ordinamento
    /// </summary>
    public short TT_order { get; set; }

    /// <summary>
    /// Proposta importo: stesso segno del totalizz/importo calcolato ? S/N  (opera con cs_autimp &lt;&gt;0)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string TT_autimpss { get; set; } = null!;
}
