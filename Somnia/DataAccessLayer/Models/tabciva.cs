using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Codici Iva
/// </summary>
[Table("tabciva")]
public partial class tabciva
{
    /// <summary>
    /// Codice Iva
    /// </summary>
    [Key]
    public short tb_codciva { get; set; }

    /// <summary>
    /// Descrizione Iva
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_desciva { get; set; }

    /// <summary>
    /// Aliquota imposta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliq { get; set; }

    /// <summary>
    /// Tipo Iva (colonna allegati) 1=impon 2=esenti e non imp. 3=art.8 c.2 4=Fuori campo 8=da ventilare
    /// </summary>
    public short tb_tipiva { get; set; }

    /// <summary>
    /// Percentuale Indeducibilita&apos; (dalla 13 portato a double) ######
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_inded { get; set; }

    /// <summary>
    /// Aliq. monofase RSM
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliqmono { get; set; }

    /// <summary>
    /// Tipo elenco imp/exp RSM
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipel { get; set; } = null!;

    /// <summary>
    /// Cod. tipo elenco RSM
    /// </summary>
    public short tb_codtpel { get; set; }

    /// <summary>
    /// Tipo acquisto per quadro A dell&apos;Iva 11 (era : &apos;N&apos; non definito &apos;R&apos; =beni dest riv  &apos;S&apos;=beni strum  &apos;L&apos; =leasing A = altro )
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_tipacq { get; set; } = null!;

    /// <summary>
    /// Monofase importo fisso RSM
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_monofissa { get; set; }

    /// <summary>
    /// Descrizione Estesa
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_desest { get; set; }

    /// <summary>
    /// Perc. compensaz. (regime agricolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percomp { get; set; }

    /// <summary>
    /// Incr. volume d&apos;affari
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_volaff { get; set; } = null!;

    /// <summary>
    /// Esenti ai fini del pro-rata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_espror { get; set; } = null!;

    /// <summary>
    /// Va nel VP1/1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_vp11 { get; set; } = null!;

    /// <summary>
    /// Va nel VP1/2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_vp12 { get; set; } = null!;

    /// <summary>
    /// Va nel VP2/1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_vp21 { get; set; } = null!;

    /// <summary>
    /// Va nel VP2/2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_vp22 { get; set; } = null!;

    /// <summary>
    /// Tipo agg. plafond (No, aquisti Interno,aquisti  Estero, Vendite)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tpaggpl { get; set; } = null!;

    /// <summary>
    /// Tipo gest. art 74ter (N=No, 1=Intreamente nella  UE 2=Interamente Fuori UE, 3=Corrisp. Misti 4=Costi misti nella UE  5=costi misti fuori UE)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_art73t { get; set; } = null!;

    /// <summary>
    /// E&apos; una aliquota detraibile? S/N/P (P=parzialmente)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_aliqdetr { get; set; } = null!;

    /// <summary>
    /// Cod. iva indetraibile corrispondente  (per codici iva con detraib. &lt;&gt; 0 e &lt;&gt;100)
    /// </summary>
    public short tb_codindetr { get; set; }

    /// <summary>
    /// Cod. iva detraibile corrispondente (per codici iva con detraib. &lt;&gt; 0 e &lt;&gt;100)
    /// </summary>
    public short tb_coddetr { get; set; }

    /// <summary>
    /// E&apos; una aliquota agricola? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_aliqagr { get; set; } = null!;

    /// <summary>
    /// Cod. iva agricolo corrispondente
    /// </summary>
    public short tb_codagr { get; set; }

    /// <summary>
    /// Art 8/38quat/72/34 u.c.? S/N (cioè taxfree, ambasciate, militari, ..)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_art838 { get; set; } = null!;

    /// <summary>
    /// Cod. iva per calcolo teorico (Per art. di cui sopra)
    /// </summary>
    public short tb_codteor { get; set; }

    /// <summary>
    /// Ammontare passaggi interni?  S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_passint { get; set; } = null!;

    /// <summary>
    /// Cod. rilancio Iva vendite
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_rilanven { get; set; }

    /// <summary>
    /// Cod. rilancio Iva acquisti
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_rilanacq { get; set; }

    /// <summary>
    /// sigla per estrazione dati (1)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_estrdat1 { get; set; }

    /// <summary>
    /// sigla per estrazione dati (2)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_estrdat2 { get; set; }

    /// <summary>
    /// Cod. iva per salto di aliquota (ventilazione)
    /// </summary>
    public short tb_mvcodiva { get; set; }

    /// <summary>
    /// codice alfanumerico (genesys)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_codcivaal { get; set; }

    /// <summary>
    /// Utilizzato solo per trimestrali: se &apos;S&apos;, in liquidazione sui movimenti con questo codice IVA non devono venir conteggiati gli interessi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_nocalcint { get; set; } = null!;

    /// <summary>
    /// Ulteriore detrazione S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ultdetr { get; set; } = null!;

    /// <summary>
    /// data inizio validità (non usato)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_idatini { get; set; }

    /// <summary>
    /// data inizio validità  (non usato)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_idatfin { get; set; }

    /// <summary>
    /// cod. controp per storno costo monofase, dare &apos;da qui NET2012
    /// </summary>
    public short tb_codcovgd { get; set; }

    /// <summary>
    /// cod. controp per storno costo monofase, avere &apos;da qui NET2012
    /// </summary>
    public short tb_codcovga { get; set; }

    /// <summary>
    /// campo stringa per usi futuri (non gestito)
    /// </summary>
    [StringLength(9)]
    [Unicode(false)]
    public string? tb_codstr1 { get; set; }

    /// <summary>
    /// campo stringa per usi futuri (non gestito)
    /// </summary>
    [StringLength(9)]
    [Unicode(false)]
    public string? tb_codstr2 { get; set; }

    /// <summary>
    /// Reverse charge automatico su acquisti (N = no, O = Oro, H = hi-tech, R = rottami ferrori, S = subappalto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_revcharge { get; set; } = null!;

    /// <summary>
    /// Reparto per stampa scontrino
    /// </summary>
    public short tb_reparto { get; set; }

    /// <summary>
    /// Escluso Art. 15
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_art15 { get; set; } = null!;

    /// <summary>
    /// Natura IVA (N1, N2, N3, ... )
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_natura { get; set; }

    /// <summary>
    /// Note codice iva
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_note { get; set; }

    /// <summary>
    /// S/N. S se il cod. iva può essere un cod. &quot;iva agevolata&quot; (es subappalto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ivarid { get; set; } = null!;

    /// <summary>
    /// Codice di collegamento per procedura esterna
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_codex { get; set; }

    /// <summary>
    /// Codice IVA reverse charge (per Fattura Elettronica)
    /// </summary>
    public short tb_codivarc { get; set; }

    /// <summary>
    /// Obsoleto (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_obsoleto { get; set; } = null!;
}
