using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Ritenute : compensi corrisposti a prof.
/// </summary>
[PrimaryKey("rt_progr", "codditt")]
[Table("ritenut")]
[Index("rt_conto", "rt_annpar", "rt_alfpar", "rt_numpar", Name = "ritenut_i117_1")]
public partial class ritenut
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. id. del compenso
    /// </summary>
    [Key]
    public int rt_progr { get; set; }

    /// <summary>
    /// Cod. conto percipiente (d7percip.pe_7codperc)
    /// </summary>
    public int rt_conto { get; set; }

    /// <summary>
    /// Anno partita
    /// </summary>
    public short rt_annpar { get; set; }

    /// <summary>
    /// Alfa partita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string rt_alfpar { get; set; } = null!;

    /// <summary>
    /// Num. partita
    /// </summary>
    public int rt_numpar { get; set; }

    /// <summary>
    /// cod. causale ricorrente (tabcaus) (cioè il tipo di compenso)
    /// </summary>
    public short rt_codtpco { get; set; }

    /// <summary>
    /// Importo compenso (comprende anche ev. quota provvigioni non soggetta....)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_compens { get; set; }

    /// <summary>
    /// Importo non soggetto a ritenuta (esclusa la quota provv. non soggetta)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_nonsogg { get; set; }

    /// <summary>
    /// Iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_iva { get; set; }

    /// <summary>
    /// Importo rit. fiscale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_ritenut { get; set; }

    /// <summary>
    /// ritenuta previdenziale carico ditta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_prritenutdit { get; set; }

    /// <summary>
    /// ritenuta prev. carico percipiente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_prritenutper { get; set; }

    /// <summary>
    /// Altri importi previdenziali (cioè enasarco)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_altriprev { get; set; }

    /// <summary>
    /// tot. da pagare (netto al fornitore, al netto delle ritenute fiscali e previdenziali)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_totdoc { get; set; }

    /// <summary>
    /// perc. ritenuta fiscale (0=non soggetto)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rt_perrite { get; set; }

    /// <summary>
    /// perc. compenso per ritenuta fiscale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rt_percomp { get; set; }

    /// <summary>
    /// perc. ritenuta prev. a carico ditta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rt_prperritedit { get; set; }

    /// <summary>
    /// perc. ritenuta prev. a carico percipiente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rt_prperriteper { get; set; }

    /// <summary>
    /// perc. compenso per ritenta prev.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rt_prpercomp { get; set; }

    /// <summary>
    /// data doc.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rt_datdoc { get; set; }

    /// <summary>
    /// flag. contab.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rt_flcont { get; set; } = null!;

    /// <summary>
    /// data reg. contab.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rt_datreg { get; set; }

    /// <summary>
    /// num. reg. contab.
    /// </summary>
    public int rt_numreg { get; set; }

    /// <summary>
    /// cod. pagamento
    /// </summary>
    public short rt_codpaga { get; set; }

    /// <summary>
    /// Cod centro di costo
    /// </summary>
    public short rt_codcena { get; set; }

    /// <summary>
    /// Cod. linea
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string rt_codcfam { get; set; } = null!;

    /// <summary>
    /// Commessa
    /// </summary>
    public int rt_commeca { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string rt_subcommeca { get; set; } = null!;

    /// <summary>
    /// Importi non sogg. a rit. ma soggetti a iva (cassa commercialisti)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_nonsoggiva { get; set; }

    /// <summary>
    /// Alfa doc (del n. fattura dopo averla ric.)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string rt_alfdoc { get; set; } = null!;

    /// <summary>
    /// Num. doc (del n. fattura dopo averla ric.)
    /// </summary>
    public int rt_numdoc { get; set; }

    /// <summary>
    /// Avviso di parcella
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rt_avvparc { get; set; } = null!;

    /// <summary>
    /// Fattura/parc ricevuta (fin qui rel 8...............................)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rt_ricfatt { get; set; } = null!;

    /// <summary>
    /// 1=lavoro autonomo 2=provvigioni
    /// </summary>
    public short rt_7tipo { get; set; }

    /// <summary>
    /// progressivo filiale di provenienza
    /// </summary>
    public short rt_7seqfil { get; set; }

    /// <summary>
    /// anno di competenza contabile (per stampe, ecc.)
    /// </summary>
    public short rt_7annoc { get; set; }

    /// <summary>
    /// numero nota provvisoria
    /// </summary>
    public int rt_7numnot { get; set; }

    /// <summary>
    /// serie nota provvisoria
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string rt_7alfnot { get; set; } = null!;

    /// <summary>
    /// data nota provvisoria
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rt_7datnot { get; set; }

    /// <summary>
    /// aliquota cassa commercialisti (0=non soggetto)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rt_7alicom { get; set; }

    /// <summary>
    /// di cui somme non soggette a ritenuta per regime convenzionale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_7noncon { get; set; }

    /// <summary>
    /// quota provvigioni non soggetta a RA (solo per Provv.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_7quopro { get; set; }

    /// <summary>
    /// ritenute sospese per eventi eccezionali
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_7ritsos { get; set; }

    /// <summary>
    /// imposta enpals
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_7impenp { get; set; }

    /// <summary>
    /// altre somme soggette a ritenuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_7altsom { get; set; }

    /// <summary>
    /// addizionale regionale trattenuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_7regtra { get; set; }

    /// <summary>
    /// addizionale regionale sospesa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_7regsos { get; set; }

    /// <summary>
    /// imponibile anni precedenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_7impopr { get; set; }

    /// <summary>
    /// ritenute operate anni precedenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_7ritpre { get; set; }

    /// <summary>
    /// abbuono
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_7abbuo { get; set; }

    /// <summary>
    /// codice altra forma assicurativa obbligatoria (GLA tabella 2 delle istruzioni - fisse a programma)
    /// </summary>
    public short rt_7codass { get; set; }

    /// <summary>
    /// data inizio attività (GLA)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rt_7iniatt { get; set; }

    /// <summary>
    /// data fine   attività (GLA)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rt_7finatt { get; set; }

    /// <summary>
    /// imponibile previdenziale (GLA)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_7imppre { get; set; }

    /// <summary>
    /// aliquota contributo previdenziale (0=non soggetto) (GLA)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rt_7alipre { get; set; }

    /// <summary>
    /// riga registrazione contabile (pn_riga)
    /// </summary>
    public int rt_rigareg { get; set; }

    /// <summary>
    /// totale fattura (somma di compenso, iva, non soggetti, cassa commercialisti) al lordo delle ritenute
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_7totfat { get; set; }

    /// <summary>
    /// cod. tributo (tabtrib)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? rt_7cdtri { get; set; }

    /// <summary>
    /// cod. divisione CA dc
    /// </summary>
    public short rt_coddivi { get; set; }

    /// <summary>
    /// Codice stabilimento/fil/negozio CA dc
    /// </summary>
    public int rt_codstab { get; set; }

    /// <summary>
    /// cod cliente CA dc
    /// </summary>
    public int rt_codcli { get; set; }

    /// <summary>
    /// Fattura ricevuta con iva Split payment in acquisto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rt_ivasplit { get; set; } = null!;

    /// <summary>
    /// Enasarco carico agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rt_enas { get; set; }

    [InverseProperty("ritenut")]
    public virtual ICollection<pagcomp> pagcomps { get; set; } = new List<pagcomp>();
}
