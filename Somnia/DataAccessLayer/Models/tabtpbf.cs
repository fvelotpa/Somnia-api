using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi Bolle/documenti magazzino
/// </summary>
[PrimaryKey("tb_codtpbf", "codditt")]
[Table("tabtpbf")]
public partial class tabtpbf
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. tipo bolla
    /// </summary>
    [Key]
    public short tb_codtpbf { get; set; }

    /// <summary>
    /// Descrizione tipo bolla
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_destpbf { get; set; }

    /// <summary>
    /// Deroga alla tabella di personalizzazione S/N (sempre S, solito)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_new506 { get; set; } = null!;

    /// <summary>
    /// Cod. contropartita testata doc
    /// </summary>
    public short tb_tcontro { get; set; }

    /// <summary>
    /// Magazzino 1
    /// </summary>
    public short tb_tmagazz { get; set; }

    /// <summary>
    /// Causale magazzino
    /// </summary>
    public short tb_tcaumag { get; set; }

    /// <summary>
    /// Listino
    /// </summary>
    public short tb_tlistin { get; set; }

    /// <summary>
    /// Scorporo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tscorpo { get; set; } = null!;

    /// <summary>
    /// Proforma
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tprofor { get; set; } = null!;

    /// <summary>
    /// Causale trasporto
    /// </summary>
    public short tb_tcautra { get; set; }

    /// <summary>
    /// Cod. centro di costo CA
    /// </summary>
    public short tb_vcodcen { get; set; }

    /// <summary>
    /// Magazzino 2
    /// </summary>
    public short tb_tmagazz2 { get; set; }

    /// <summary>
    /// Da fatturareN=no S=Segue fattura F=segue fatt./ric.fisc.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flresocl { get; set; } = null!;

    /// <summary>
    /// Caus. scarico prod
    /// </summary>
    public short tb_tcauscap { get; set; }

    /// <summary>
    /// Mag. scarico prod./impegni prod.
    /// </summary>
    public short tb_tmagimp { get; set; }

    /// <summary>
    /// Prest. serv. (S/N, N=cessione di beni)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_prestserv { get; set; } = null!;

    /// <summary>
    /// Doc. di acconto (Si=doc di acconto /N=no doc di acc. E=evade doc. d&apos;acconto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flacconto { get; set; } = null!;

    /// <summary>
    /// Fattura ad esigibilità differita
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_fattsosp { get; set; } = null!;

    /// <summary>
    /// Prezzi e sconti in stampa bolla
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_przbol { get; set; } = null!;

    /// <summary>
    /// Fattura/nota accr. autotrasportatori (non gestito per ora)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_autotr { get; set; } = null!;

    /// <summary>
    /// E&apos; un doc di reso ? (per invers. contropartite articolo e stanziamenti note accredito da ric.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_resoclfor { get; set; } = null!;

    /// <summary>
    /// Status iniziale doc: sul campo tm_vistato :S/N T=traf. su palmare ; per Ric. merce : N=caricato in b.o. E=stampate etich. T=preso in car P=sospeso su palm S=complet.riscontro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_vistato { get; set; } = null!;

    /// <summary>
    /// Fattura con iva di cassa---- &apos;da qui rel 15/2010
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_fattivac { get; set; } = null!;

    /// <summary>
    /// Causale mov. c.a. ddt e/o consumi di materiale (produz.)  per spese di piede
    /// </summary>
    public short tb_codcacadd { get; set; }

    /// <summary>
    /// cod. divisione c.a.
    /// </summary>
    public short tb_coddivi { get; set; }

    /// <summary>
    /// Fattura di acquisto in regime di reverse charge ---- fino qui net 2011 S = si, n = no, m = documento misto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_fattrevch { get; set; } = null!;

    /// <summary>
    /// Fattura / nota accred extracee (da non usare per acquisti intra) genera una reg. in CG senza IV
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_fattextrc { get; set; } = null!;

    /// <summary>
    /// Codice Causale di CG da utilizzare per contabilizzazione doc. di magazzino (se non impostata viene presa quella di tabpeve/tabpeac)
    /// </summary>
    public short tb_codcauc { get; set; }

    /// <summary>
    /// tipi documento (ordini/impegni) in cui può essere utilizzato, separati da &apos;;&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_tiporkok { get; set; }

    /// <summary>
    /// Non esporre il riferimento del ddt riepilogato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_norifddt { get; set; } = null!;

    /// <summary>
    /// data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datfin { get; set; }

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datini { get; set; }

    /// <summary>
    /// Proponi magazzino di conto lavoro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_magazcl { get; set; } = null!;

    /// <summary>
    /// Non estrarre FE per documenti emessi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_fenoelab { get; set; } = null!;

    /// <summary>
    /// TIpo documento fattura elettronica
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_fetipodoc { get; set; }

    /// <summary>
    /// Documento ricevuto estratto per soggetti esonerati (estrazione gestita solo in cube)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_fericeson { get; set; } = null!;

    /// <summary>
    /// Estrai FE in formato semplificato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_fesempl { get; set; } = null!;

    /// <summary>
    /// Estrai FE per consorzi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_feconsorzi { get; set; } = null!;
}
