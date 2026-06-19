using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "ai_aanno")]
[Table("TTANAZIVA")]
public partial class TTANAZIVA
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// anno iva
    /// </summary>
    [Key]
    public short ai_aanno { get; set; }

    /// <summary>
    /// Periodo Intra vendite: A=anno, M=mese T=trimestre N=non soggetto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_intraper { get; set; } = null!;

    /// <summary>
    /// Periodo Intra acquisti: A=anno, M=mese T=trimestre N=non soggetto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_intraperacq { get; set; } = null!;

    /// <summary>
    /// Indicazione valore statistico su vendite (intra mensile)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_valstven { get; set; } = null!;

    /// <summary>
    /// Indicazione valore statistico su acquisti (intra mensile)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_valstacq { get; set; } = null!;

    /// <summary>
    /// cod iva prioritario
    /// </summary>
    public short ai_codivapr { get; set; }

    /// <summary>
    /// Iva di gruppo S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_ivagrup { get; set; } = null!;

    /// <summary>
    /// cod. ditta capogruppo
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? ai_codditcg { get; set; }

    /// <summary>
    /// Data inizio liquidazione iva di gruppo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ai_dtinivgr { get; set; }

    /// <summary>
    /// Data fine liquidazione iva di gruppo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ai_dtfiivgr { get; set; }

    /// <summary>
    /// Tipo liquidazione O=ordinaria D=differita di 1 mese
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_tpliqui { get; set; } = null!;

    /// <summary>
    /// Gest. più attività iva N=Unica, Separata per obbligo, sep. per Opzione, sep. non ai fini Iva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_multatt { get; set; } = null!;

    /// <summary>
    /// cod. ditta madre
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? ai_codditma { get; set; }

    /// <summary>
    /// cod. ditta figlia
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? ai_codditfi { get; set; }

    /// <summary>
    /// Sezione per la stampa della liquidazione iva riepilogativa (R=reg. riepilogativo, V=vendite 1.a att. A=acquisti 1.a att. C=corr. 1.att)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_sezliqriep { get; set; } = null!;

    /// <summary>
    /// soggetta a comunicaz. dati iva S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_comdatiiva { get; set; } = null!;

    /// <summary>
    /// soggetta a dich. annuale iva S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_dichanniva { get; set; } = null!;

    /// <summary>
    /// Registro unico S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_regunico { get; set; } = null!;

    /// <summary>
    /// verifica preesistenza doc. iva N=no 2=su doc e prot. 3=su n.doc 4=su prot. (5 e 6 non usate)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_verdociva { get; set; } = null!;

    /// <summary>
    /// Utilizzazione credito iva A=automatico M=manuale F=in F24 I=in Iva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_utilcred { get; set; } = null!;

    /// <summary>
    /// Calcolo acconto dicembre N=non sogg, D=da dich. M=da movimenti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_calcacc12 { get; set; } = null!;

    /// <summary>
    /// Gest. plafond S=fisso M=mobile N=no
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_gesplaf { get; set; } = null!;

    /// <summary>
    /// Commercio elettronico : esercizio di attività ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_comelfl { get; set; } = null!;

    /// <summary>
    ///                                     indirizzo sito WEB
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? ai_comelind { get; set; }

    /// <summary>
    ///                                     tipo sito : P=proprio / O=ospitante
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_comeltis { get; set; } = null!;

    /// <summary>
    ///                                     se Ospitante:indirizzo Internet Service Provider
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? ai_comelisp { get; set; }

    /// <summary>
    ///                                     data operazione  (per mod.AA7/9)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ai_comelini { get; set; }

    /// <summary>
    ///                                    tipo operaione (A=apertura, V=variazione, C=chiusura)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ai_comtipop { get; set; } = null!;

    /// <summary>
    /// N. ultima pagina reg. iva riepilogativo (se utilizzato)
    /// </summary>
    public int ai_pgulrir { get; set; }

    /// <summary>
    /// N. ultima pagina reg. iva riepilogativo di gruppo (se utilizzato)
    /// </summary>
    public int ai_pgulrirgr { get; set; }
}
