using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("rtp_progr", "rtp_numrata", "codditt", "instid")]
[Table("TTSTSDIC")]
public partial class TTSTSDIC
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Identif. del compenso/fattura
    /// </summary>
    [Key]
    public int rtp_progr { get; set; }

    /// <summary>
    /// numero rata
    /// </summary>
    [Key]
    public short rtp_numrata { get; set; }

    /// <summary>
    /// importo effettivamente pagato (riferito a rt_totdoc, cioè al netto da pagare)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_imppag { get; set; }

    /// <summary>
    /// Data pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rtp_datpag { get; set; }

    /// <summary>
    /// importo ritenuta da versare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_impritenut { get; set; }

    /// <summary>
    /// importo prev. carico ditta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_prritendit { get; set; }

    /// <summary>
    /// importo prev. carico percipiente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_prritenper { get; set; }

    /// <summary>
    /// 1=lavoro autonomo(LA)  2=provvigioni (PR)
    /// </summary>
    public short rtp_7tipo { get; set; }

    /// <summary>
    /// anno di competenza stampa certificazione
    /// </summary>
    public short rtp_7annoc { get; set; }

    /// <summary>
    /// indennità a titolo di percezione (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rtp_7indep { get; set; } = null!;

    /// <summary>
    /// anno diritto percezione
    /// </summary>
    public short rtp_7annop { get; set; }

    /// <summary>
    /// codice causale ricorrente/tipo compenso (tabella tabcaus)
    /// </summary>
    public short rtp_7cdcau { get; set; }

    /// <summary>
    /// codice tributo (tabtrib)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? rtp_7cdtri { get; set; }

    /// <summary>
    /// frazione totale fattura
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7totfat { get; set; }

    /// <summary>
    /// importo iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_iva { get; set; }

    /// <summary>
    /// somme non soggette a ritenuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_nonsogg { get; set; }

    /// <summary>
    /// importo cassa commercialisti (non soggetti RA ma soggetti a Iva)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_nonsoggiva { get; set; }

    /// <summary>
    /// compenso (imponibile irpef)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_compens { get; set; }

    /// <summary>
    /// altri previdenziali =  enasarco (solo per PR)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_altriprev { get; set; }

    /// <summary>
    /// di cui somme non soggette a ritenuta per regime convenzionale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7noncon { get; set; }

    /// <summary>
    /// quota provvigioni non soggetta (solo per PR)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7quopro { get; set; }

    /// <summary>
    /// ritenute sospese per eventi eccezionali
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7ritsos { get; set; }

    /// <summary>
    /// imposta enpals
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7impenp { get; set; }

    /// <summary>
    /// altre somme soggette a ritenuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7altsom { get; set; }

    /// <summary>
    /// addizionale regionale trattenuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7regtra { get; set; }

    /// <summary>
    /// addizionale regionale sospesa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7regsos { get; set; }

    /// <summary>
    /// aliquota contributo previdenziale (0=non soggetto) (GLA)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rtp_7alipre { get; set; }

    /// <summary>
    /// tipo riga pagamento/nota accr.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rtp_tipomov { get; set; } = null!;

    /// <summary>
    /// perc. ritenuta fiscale (0=non soggetto)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rtp_perrite { get; set; }

    /// <summary>
    /// perc. compenso per ritenuta fiscale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rtp_percomp { get; set; }

    /// <summary>
    /// Rag.sociale/Cognome-Nome (da qui : prelevati da anagra/anasto)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string rtp_descr1 { get; set; } = null!;

    /// <summary>
    /// Rag.sociale  (2.a parte)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? rtp_descr2 { get; set; }

    /// <summary>
    /// Sede anagrafica:Indirizzo (sede anagrafica = indirizzo 0 ; cod.sede 1)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? rtp_indir { get; set; }

    /// <summary>
    ///                         Cap
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? rtp_cap { get; set; }

    /// <summary>
    ///                         Citta&apos;/localita&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? rtp_citta { get; set; }

    /// <summary>
    ///                         Provincia  (EE se estero)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? rtp_prov { get; set; }

    /// <summary>
    ///                         Codice stato estero
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? rtp_stato { get; set; }

    /// <summary>
    /// Cod.Fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? rtp_codfis { get; set; }

    /// <summary>
    /// Partita Iva attribuita in Italia
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string? rtp_pariva { get; set; }

    /// <summary>
    /// luogo di nascita/costituzione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? rtp_luognasc { get; set; }

    /// <summary>
    /// data nascita costituzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rtp_datnasc { get; set; }

    /// <summary>
    /// prov. nasc/costituzione
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? rtp_pronasc { get; set; }

    /// <summary>
    /// cod. percipiente (d7percip) , da ritenut
    /// </summary>
    public int rtp_codperc { get; set; }

    /// <summary>
    /// data doc. (da ritenut)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rtp_datdoc { get; set; }

    /// <summary>
    /// num doc. ( da ritenut)
    /// </summary>
    public int rtp_numdoc { get; set; }

    /// <summary>
    /// alfa doc (da ritenut)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string rtp_alfdoc { get; set; } = null!;

    /// <summary>
    /// descr tributo (da tabtrib)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? rtp_destrib { get; set; }
}
