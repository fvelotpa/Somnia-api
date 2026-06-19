using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Forme di pagamento
/// </summary>
[Table("tabpaga")]
public partial class tabpaga
{
    /// <summary>
    /// Codice Pagamento
    /// </summary>
    [Key]
    public short tb_codpaga { get; set; }

    /// <summary>
    /// Descrizione Pagamento
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_despaga { get; set; }

    /// <summary>
    /// Tipo Pagamento
    /// </summary>
    public short tb_tippaga { get; set; }

    /// <summary>
    /// Numero rate
    /// </summary>
    public short tb_numrate { get; set; }

    /// <summary>
    /// Decorrenza prima rata
    /// </summary>
    public short tb_gioiniz { get; set; }

    /// <summary>
    /// Periodicita&apos;
    /// </summary>
    public short tb_gioperi { get; set; }

    /// <summary>
    /// Tipo Scadenza
    /// </summary>
    public short tb_decpaga { get; set; }

    /// <summary>
    /// Eccezione prima rata
    /// </summary>
    public short tb_prirata { get; set; }

    /// <summary>
    /// 1.o Mese esluso
    /// </summary>
    public short tb_mesees1 { get; set; }

    /// <summary>
    /// 2.o Mese escluso
    /// </summary>
    public short tb_mesees2 { get; set; }

    /// <summary>
    /// Sconto pagamento
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scopaga { get; set; }

    /// <summary>
    /// Spese incasso
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_speinca { get; set; }

    /// <summary>
    /// Giorno Fisso
    /// </summary>
    public short tb_giofiss { get; set; }

    /// <summary>
    /// Condiz. partiolari
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flcondp { get; set; } = null!;

    /// <summary>
    /// Tipo pag. 1.a rata
    /// </summary>
    public short tb_tipp_1 { get; set; }

    /// <summary>
    /// Tipo pag. 2.a rata
    /// 
    /// </summary>
    public short tb_tipp_2 { get; set; }

    /// <summary>
    /// Tipo pag. 3.a rata
    /// </summary>
    public short tb_tipp_3 { get; set; }

    /// <summary>
    /// Tipo pag. 4.a rata
    /// </summary>
    public short tb_tipp_4 { get; set; }

    /// <summary>
    /// Tipo pag. 5.a rata
    /// </summary>
    public short tb_tipp_5 { get; set; }

    /// <summary>
    /// Tipo pag. 6.a rata
    /// </summary>
    public short tb_tipp_6 { get; set; }

    /// <summary>
    /// Quota % rata 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_quota_1 { get; set; }

    /// <summary>
    /// Quota % rata 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_quota_2 { get; set; }

    /// <summary>
    /// Quota % rata 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_quota_3 { get; set; }

    /// <summary>
    /// Quota % rata 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_quota_4 { get; set; }

    /// <summary>
    /// Quota % rata 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_quota_5 { get; set; }

    /// <summary>
    /// Quota % rata 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_quota_6 { get; set; }

    /// <summary>
    /// Des. rata 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desp_1 { get; set; }

    /// <summary>
    /// Des. rata 2
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desp_2 { get; set; }

    /// <summary>
    /// Des. rata 3
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desp_3 { get; set; }

    /// <summary>
    /// Des. rata 4
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desp_4 { get; set; }

    /// <summary>
    /// Des. rata 5
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desp_5 { get; set; }

    /// <summary>
    /// Des. rata 6
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desp_6 { get; set; }

    /// <summary>
    /// GG dec. rata 1
    /// </summary>
    public short tb_giorni_1 { get; set; }

    /// <summary>
    /// GG dec. rata 2
    /// </summary>
    public short tb_giorni_2 { get; set; }

    /// <summary>
    /// GG dec. rata 3
    /// </summary>
    public short tb_giorni_3 { get; set; }

    /// <summary>
    /// GG dec. rata 4
    /// </summary>
    public short tb_giorni_4 { get; set; }

    /// <summary>
    /// GG dec. rata 5
    /// </summary>
    public short tb_giorni_5 { get; set; }

    /// <summary>
    /// GG dec. rata 6
    /// </summary>
    public short tb_giorni_6 { get; set; }

    /// <summary>
    /// Base per calcolo quota cond. part. 1 (R=residuo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_base_1 { get; set; } = null!;

    /// <summary>
    /// Base per calcolo quota cond. part. 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_base_2 { get; set; } = null!;

    /// <summary>
    /// Base per calcolo quota cond. part. 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_base_3 { get; set; } = null!;

    /// <summary>
    /// Base per calcolo quota cond. part. 4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_base_4 { get; set; } = null!;

    /// <summary>
    /// Base per calcolo quota cond. part. 5
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_base_5 { get; set; } = null!;

    /// <summary>
    /// Base per calcolo quota cond. part. 6
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_base_6 { get; set; } = null!;

    /// <summary>
    /// Data fissa decorrenza pag.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datafdec { get; set; }

    /// <summary>
    /// Sposta di un mese le rate succ. (per mesi esclusi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_shiftm { get; set; } = null!;

    /// <summary>
    /// Decorrenza seconda rata
    /// </summary>
    public short tb_gioiniz2 { get; set; }

    /// <summary>
    /// Conto cassa contab. pagamento/incasso
    /// </summary>
    public int tb_concassp { get; set; }

    /// <summary>
    /// n. giorni anticipo (CH)
    /// </summary>
    public short tb_nggant { get; set; }

    /// <summary>
    /// sconto anticipo (CH)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scoant { get; set; }

    /// <summary>
    /// Tipo incasso ecr (blank = non def., C=contanti, &apos;A&apos;=assegni V=carte di credito B=bancomat F=finanz. Z=altro &apos;P&apos;=Buono Pasto,&apos;T&apos;=Tessera, &apos;S&apos;=Buono Sconto)  
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipincecr { get; set; } = null!;

    /// <summary>
    /// Cod. sottotipo pagamento
    /// </summary>
    public short tb_codstpg { get; set; }

    /// <summary>
    /// Modalità di incasso (per intrastat servizi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_codmodi { get; set; } = null!;

    /// <summary>
    /// S=usa giorni calendario, &apos; &apos;=usa giorni commerciali (default)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ggcalend { get; set; } = null!;

    /// <summary>
    /// Visibile da modulo collegamento e-commerce (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_webvis { get; set; } = null!;

    /// <summary>
    /// Modalità di pagamento per fattura elettronica es &apos;MP05&apos;
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_modpagafe { get; set; } = null!;

    /// <summary>
    /// Modalità di pagamento per fattura elettronica  cond. part. 1
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_modpagafe_1 { get; set; } = null!;

    /// <summary>
    /// Modalità di pagamento per fattura elettronica  cond. part. 2
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_modpagafe_2 { get; set; } = null!;

    /// <summary>
    /// Modalità di pagamento per fattura elettronica  cond. part. 3
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_modpagafe_3 { get; set; } = null!;

    /// <summary>
    /// Modalità di pagamento per fattura elettronica  cond. part. 4
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_modpagafe_4 { get; set; } = null!;

    /// <summary>
    /// Modalità di pagamento per fattura elettronica  cond. part. 5
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_modpagafe_5 { get; set; } = null!;

    /// <summary>
    /// Modalità di pagamento per fattura elettronica  cond. part. 6
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_modpagafe_6 { get; set; } = null!;

    /// <summary>
    /// Sconto pagamento finanziario (nei documenti viene considerato solo nel totale documento come abbuono)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scopagaf { get; set; }

    /// <summary>
    /// Codice di collegamento per procedura esterna
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_codex { get; set; }

    /// <summary>
    /// Usa data competenza IVA (al posto di fata fattura, per tipo scadenza &quot;Data fattura&quot;, &quot;Fine mese&quot;, &quot;fine mese esclusa 1 rata&quot;)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_fldtcomiva { get; set; } = null!;

    /// <summary>
    /// Pagamento utilizzabile da BusinessUp
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_pagambup { get; set; } = null!;

    /// <summary>
    /// Tipo di credito (WPOS)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_wpostpcred { get; set; } = null!;

    /// <summary>
    /// Tipo di buono pasto (WPOS)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_wpostpbpasto { get; set; } = null!;

    /// <summary>
    /// Comando WPOS in deroga
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_wposcmd { get; set; }
}
