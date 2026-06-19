using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// tabella frontiere incassi e pagamenti e rid (per energy)
/// </summary>
[Table("nrgincp")]
public partial class nrgincp
{
    /// <summary>
    /// cod. ditta
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo
    /// </summary>
    [Key]
    public int ip_progr { get; set; }

    /// <summary>
    /// data e ora immissione record
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ip_datins { get; set; }

    /// <summary>
    /// trattato S/N/F dal programma di destinazione &lt;-----
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ip_fltrattato { get; set; } = null!;

    /// <summary>
    /// data e ora trattamento  record &lt;-----
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ip_ultagg { get; set; }

    /// <summary>
    /// tipo record : A=RID EMESSO E PRESENTATO   B =INCASSO DA CLIENTE  C=COMPENSAZIONE SCAD. ATT. CON NOTA ACCR. D=PAGAMENTO A CLI  E=COMPENSAZ. SCAD. PASS CON FATTURA &lt;--- F=INSOLUTI SU RID  G= INCASSI BANCOPOSTA H=raggruppa partite/scadenze RID
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ip_tipork { get; set; } = null!;

    /// <summary>
    /// tipo pagamento ( 2 = ric. bancaria 3 = rim. diretta  5 = bonifico 6 = RID 7=bancoposta )
    /// </summary>
    public short ip_tippaga { get; set; }

    /// <summary>
    /// cod. cliente
    /// </summary>
    public int ip_conto { get; set; }

    /// <summary>
    /// anno doc/partita
    /// </summary>
    public short ip_annpar { get; set; }

    /// <summary>
    /// alfa doc/partita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ip_alfpar { get; set; } = null!;

    /// <summary>
    /// numero partita/documento
    /// </summary>
    public int ip_numpar { get; set; }

    /// <summary>
    /// Numero rata
    /// </summary>
    public short ip_numrata { get; set; }

    /// <summary>
    /// anno doc/partita per compensazione
    /// </summary>
    public short ip_annparc { get; set; }

    /// <summary>
    /// alfa doc/partitaper compensazione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ip_alfparc { get; set; } = null!;

    /// <summary>
    /// numero partita/documento per compensazione
    /// </summary>
    public int ip_numparc { get; set; }

    /// <summary>
    /// Numero rata per compensazione
    /// </summary>
    public short ip_numratac { get; set; }

    /// <summary>
    /// conto banca
    /// </summary>
    public int ip_contoban { get; set; }

    /// <summary>
    /// importo (il segno dipende da ip_tipork, salvo il caso H in cui il segno meno in questo campo sta per&apos; Avere&apos;)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? ip_importo { get; set; }

    /// <summary>
    /// Data registrazione da attribuire
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ip_datreg { get; set; }

    /// <summary>
    /// data doc (altriemnti quello originale o data registrazione )
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ip_datdoc { get; set; }

    /// <summary>
    /// data scadenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ip_datscad { get; set; }

    /// <summary>
    /// Data distinta (data presentazione)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ip_datdist { get; set; }

    /// <summary>
    /// riferimento / numero doc . enel
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ip_rifdescr { get; set; }

    /// <summary>
    /// descrizione supplementare prima nota/scadenz
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ip_descriz { get; set; }

    /// <summary>
    /// data iniz. compet. economica (&apos; qui non ci sono mov. economici !)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ip_datini { get; set; }

    /// <summary>
    /// data fine compet. economica (idem c.s.)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ip_datfin { get; set; }

    /// <summary>
    /// data valuta
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ip_datvalu { get; set; }

    /// <summary>
    /// cod. destinazione (indirizzo diverso)
    /// </summary>
    public int ip_coddest { get; set; }

    /// <summary>
    /// num distinta presentazione
    /// </summary>
    public int ip_numdist { get; set; }

    /// <summary>
    /// num commessa CA (non significativo)
    /// </summary>
    public int ip_commeca { get; set; }

    /// <summary>
    /// Spese bancarie per  insoluto (per gli insoluti)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ip_speins { get; set; }

    /// <summary>
    /// numero registrazione attribuito dal programma di destinazione &lt;----
    /// </summary>
    public int ip_numreg { get; set; }
}
