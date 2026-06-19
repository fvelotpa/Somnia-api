using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "rxp_datreg", "rxp_numreg", "rxp_rigareg", "codditt")]
[Table("TTSTCRON")]
public partial class TTSTCRON
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Data registrazione
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime rxp_datreg { get; set; }

    /// <summary>
    /// Numero registrazione
    /// </summary>
    [Key]
    public int rxp_numreg { get; set; }

    /// <summary>
    /// Riga registrazione
    /// </summary>
    [Key]
    public int rxp_rigareg { get; set; }

    /// <summary>
    /// data incasso/pagamento (null=non incassata)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rxp_dtincp { get; set; }

    /// <summary>
    /// data reg. contab. della fattura orig.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rxp_datregr { get; set; }

    /// <summary>
    /// num. reg. contab. della fattura orig.
    /// </summary>
    public int rxp_numregr { get; set; }

    /// <summary>
    /// riga registrazione contabile  della fatt. origin.
    /// </summary>
    public int rxp_rigaregr { get; set; }

    /// <summary>
    /// Cod. conto cli/forn
    /// </summary>
    public int rxp_conto { get; set; }

    /// <summary>
    /// tipo record: 1=incasso  2=n.a. cliente a storno fatt. 3=pagamento 4=n.a. da fornitore a storno fattura
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rxp_tipork { get; set; } = null!;

    /// <summary>
    /// Alfa doc
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string rxp_alfdoc { get; set; } = null!;

    /// <summary>
    /// Num. doc
    /// </summary>
    public int rxp_numdoc { get; set; }

    /// <summary>
    /// data doc.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rxp_datdoc { get; set; }

    /// <summary>
    /// Progressivo colonna incassi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_cassainc { get; set; }

    /// <summary>
    /// Progressivo colonna pagamenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_cassapag { get; set; }

    /// <summary>
    /// Progressivo colonna banca prelevamenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_bancapre { get; set; }

    /// <summary>
    /// Progressivo colonna banca versamenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_bancaver { get; set; }

    /// <summary>
    /// Progressivo colonna terzi incassi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_terziinc { get; set; }

    /// <summary>
    /// Progressivo colonna terzi pagamenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_terzipag { get; set; }

    /// <summary>
    /// Progressivo colonna ritenute
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_ritenut { get; set; }

    /// <summary>
    /// Progressivo colonna iva compensi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_ivacomp { get; set; }

    /// <summary>
    /// Progressivo colonna iva acquisti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_ivaacq { get; set; }

    /// <summary>
    /// anno di competenza contabile/iva (1900-2100)
    /// </summary>
    public short rxp_7annoc { get; set; }

    /// <summary>
    /// n. progressivo sul registro
    /// </summary>
    public int rxp_progrreg { get; set; }

    /// <summary>
    /// conto cassa/banca
    /// </summary>
    public int rxp_concasban { get; set; }

    /// <summary>
    /// Descr. conto cassa/banca (per il registro  cron.)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? rxp_desconcb { get; set; }

    /// <summary>
    /// Importo da stampare nella colonna c/terzi (?)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_impcterzi { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int rxp_conto1 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? rxp_desconto1 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? rxp_impcont1 { get; set; }

    /// <summary>
    /// n. tot. cronologico 1.a controp.
    /// </summary>
    public int? rxp_totcron1 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int rxp_conto2 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? rxp_desconto2 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? rxp_impcont2 { get; set; }

    /// <summary>
    /// n. tot. cronologico 1.a controp.
    /// </summary>
    public int? rxp_totcron2 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int rxp_conto3 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? rxp_desconto3 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? rxp_impcont3 { get; set; }

    /// <summary>
    /// n. tot. cronologico 1.a controp.
    /// </summary>
    public int? rxp_totcron3 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int rxp_conto4 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? rxp_desconto4 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? rxp_impcont4 { get; set; }

    /// <summary>
    /// n. tot. cronologico 1.a controp.
    /// </summary>
    public int? rxp_totcron4 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int rxp_conto5 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? rxp_desconto5 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? rxp_impcont5 { get; set; }

    /// <summary>
    /// n. tot. cronologico 1.a controp.
    /// </summary>
    public int? rxp_totcron5 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int rxp_conto6 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? rxp_desconto6 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? rxp_impcont6 { get; set; }

    /// <summary>
    /// n. tot. cronologico 1.a controp.
    /// </summary>
    public int? rxp_totcron6 { get; set; }

    /// <summary>
    /// Cod. conto 1.a controp.
    /// </summary>
    public int rxp_conto7 { get; set; }

    /// <summary>
    /// descr. prima contropartita
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? rxp_desconto7 { get; set; }

    /// <summary>
    /// importo 1.a contropartita
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? rxp_impcont7 { get; set; }

    /// <summary>
    /// n. tot. cronologico 1.a controp.
    /// </summary>
    public int? rxp_totcron7 { get; set; }

    /// <summary>
    /// Rag.sociale/Cognome-Nome (da qui : prelevati da anagra/anasto)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string rxp_descr1 { get; set; } = null!;

    /// <summary>
    /// Rag.sociale  (2.a parte)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? rxp_descr2 { get; set; }

    /// <summary>
    /// Sede anagrafica:Indirizzo (sede anagrafica = indirizzo 0 ; cod.sede 1)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? rxp_indir { get; set; }

    /// <summary>
    ///                         Cap
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? rxp_cap { get; set; }

    /// <summary>
    ///                         Citta&apos;/localita&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? rxp_citta { get; set; }

    /// <summary>
    ///                         Provincia  (EE se estero)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? rxp_prov { get; set; }

    /// <summary>
    ///                         Codice stato estero
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? rxp_stato { get; set; }

    /// <summary>
    /// Cod.Fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? rxp_codfis { get; set; }

    /// <summary>
    /// Partita Iva attribuita in Italia
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string? rxp_pariva { get; set; }

    /// <summary>
    /// numero riga progressivo di registro (non usato)
    /// </summary>
    public int rxp_progr { get; set; }

    /// <summary>
    /// registro incassi/pagam. importo  incassi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_ipinc { get; set; }

    /// <summary>
    /// registro incassi/pagam. importo netto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_ipnetto { get; set; }

    /// <summary>
    /// registro incassi/pagam. importo spese anticipate
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_ipspeant { get; set; }

    /// <summary>
    /// registro incassi/pagam. importo ritenute
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_ipriten { get; set; }

    /// <summary>
    /// registro incassi/pagam. importo pagamenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rxp_ippag { get; set; }
}
