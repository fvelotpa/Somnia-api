using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Impostazione conti/controp. causali di contabilita&apos;
/// </summary>
[PrimaryKey("cs_codcauc", "cs_riga")]
[Table("caucset")]
public partial class caucset
{
    /// <summary>
    /// Codice Causale
    /// </summary>
    [Key]
    public short cs_codcauc { get; set; }

    /// <summary>
    /// riga registrazione (=cod. movimento base)
    /// </summary>
    [Key]
    public short cs_riga { get; set; }

    /// <summary>
    /// dare/avere (D=dare (proposto) A=avere (proposto) blank=qualsiasi B=avere obbligato E=dare obbligato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_darave { get; set; } = null!;

    /// <summary>
    /// Tipo conto blank qualsisai C=clienti F=fornitori S=sottoconti P=patrimoniali E=economici O=d&apos;ordine Z=riepilogativi K=costi R=ricavi A=attività Q=passività
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_tcd { get; set; } = null!;

    /// <summary>
    /// Conto proposto (-1 = quello associato al cli/forn della prima riga)
    /// </summary>
    public int cs_cd { get; set; }

    /// <summary>
    /// Cod mastro proposto
    /// </summary>
    public int cs_mastrod { get; set; }

    /// <summary>
    /// cod Controp proposto
    /// </summary>
    public short cs_ccd { get; set; }

    /// <summary>
    /// descr. riga
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? cs_desriga { get; set; }

    /// <summary>
    /// aiuto riga
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? cs_helpriga { get; set; }

    /// <summary>
    /// Proposta/obbligo conto-mastro (P=conto Proposto O=conto Obbligatorio M=obb. mastro, conto proposto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_propobb { get; set; } = null!;

    /// <summary>
    /// Tipo mov. incassi/pagmanti (0=non int 1=Reg.inc.+ 2=reg.inc- 3=reg.pagam.+ 4=reg.pagam.-)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_movincp { get; set; } = null!;

    /// <summary>
    /// Tipo mov. in registro cron. (0=non int 1=Cassa 2=banca 3=terzi/cassa 4=terzi/banca 5=Reddito 6=Cassa a banca 7=fatt.non inc./pag. 8=nota accr. a storno fattura)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_movcron { get; set; } = null!;

    /// <summary>
    /// Descr. per L.G. e partitari (se blank o null  proporrà  tb_descauc)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? cs_descauc { get; set; }

    /// <summary>
    /// Tipo operatività (0=1 volta, 2=fino a residuo uguale a 0, 3=fino a richeista cambio sequenza)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_tipoop { get; set; } = null!;

    /// <summary>
    /// Automatismo composiz. descr. supp.(pn_descr) (0=nessuno, 1=data e n. documento 2= data ndoc e descr. 1.a controp 3=desc. 1.a controp.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_autdescau { get; set; } = null!;

    /// <summary>
    /// Automatismo proposta importo (0=nessuno, 11-30 totalizzatori relativi 1=tot imponibile 2=tot imposta 3=seq. precedente 4=iva detr. 5 =iva indetr. 6=impon.detr. 7=impon.non detr.  8=residuo d/a 9=riga precedente 31=rit. d&apos;acc. 32=enasarco 33=contrib.c.per)
    /// </summary>
    public short cs_autimp { get; set; }

    /// <summary>
    /// incrementa totalizzatore  (0=nessuno, 11-30 totalizzatori relativi .)
    /// </summary>
    public short cs_incrtot1 { get; set; }

    /// <summary>
    /// incrementa totalizzatore  (0=nessuno, 11-30 totalizzatori relativi .)
    /// </summary>
    public short cs_incrtot2 { get; set; }

    /// <summary>
    /// Automatismo proposta contropartita (0=nessuno,  &gt;0 = riga precedente (del cod. mov. base) -1 = riga precedente della registr.)
    /// </summary>
    public short cs_autcontr { get; set; }

    /// <summary>
    /// Ordinamento
    /// </summary>
    public short cs_order { get; set; }

    /// <summary>
    /// Eliminato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_deleted { get; set; } = null!;

    /// <summary>
    /// Proposta importo: stesso segno del totalizz/importo calcolato ? S/N  (opera con cs_autimp &lt;&gt;0)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_autimpss { get; set; } = null!;

    /// <summary>
    /// Tipo mov. ritenute-percipienti (0=normale 1=documento   2= incasso/pag 3=vers. rit. previd.  4=vers. ritenuta 5=nota accr. a storno fattura)
    /// </summary>
    public short cs_tipmovr { get; set; }

    /// <summary>
    /// Tipo mov. cespiti (0=normale 1=agg. cespiti)
    /// </summary>
    public short cs_tipmovc { get; set; }

    /// <summary>
    /// Importo proposto non modoficabile S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cs_impnonm { get; set; } = null!;

    /// <summary>
    /// Automatismo proposta conto (0=conto o controp. indicato, se indicato -1 quello associato al cli/forn della prima riga, 1-20 quello inserito alla sequenza 1-20 )
    /// </summary>
    public short cs_autconto { get; set; }

    /// <summary>
    /// Causale mov. c.a. costi &apos; NEW
    /// </summary>
    public short cs_codcacad { get; set; }

    /// <summary>
    /// Causale mov. c.a.ricavi &apos; NEW
    /// </summary>
    public short cs_codcacaa { get; set; }
}
