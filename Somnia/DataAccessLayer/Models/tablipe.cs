using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Liquidazioni periodiche Iva
/// </summary>
[PrimaryKey("codditt", "tb_lipeanno", "tb_lipemese", "tb_lipecodatti", "tb_lpmentri")]
[Table("tablipe")]
public partial class tablipe
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short tb_lipeanno { get; set; }

    /// <summary>
    /// Mese o trimetre (per i trimestrali 3=1.o trim, 6=2.o trim, 9=3.o trim 12=4.o trim)  13 = acc. iva dicembre 14=iva annuale
    /// </summary>
    [Key]
    public short tb_lipemese { get; set; }

    /// <summary>
    /// Cod. attività (0=riepilogativo, -1 = liq. di gruppo)
    /// </summary>
    [Key]
    public short tb_lipecodatti { get; set; }

    /// <summary>
    /// Liquidazione Mensile/Trimestrale/Annuale
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_lpmentri { get; set; } = null!;

    /// <summary>
    /// Imposta dovuta su vendite
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_totivadov { get; set; }

    /// <summary>
    /// Imposta deducibile su acquisti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_totivaded { get; set; }

    /// <summary>
    /// Credito (o debito) precedente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_credebpre { get; set; }

    /// <summary>
    /// Importo Interessi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_interessi { get; set; }

    /// <summary>
    /// Altri Importi (obsoleto)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_altriimpo { get; set; }

    /// <summary>
    /// Iva da versare (esclusi gli  interessi per i trimestrali)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_ivadavers { get; set; }

    /// <summary>
    /// Iva a credito
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_ivaacredi { get; set; }

    /// <summary>
    /// Importo versamento (INPUT UTENTE)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_versimpo { get; set; }

    /// <summary>
    /// Data Versamento  (INPUT UTENTE)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_versdata { get; set; }

    /// <summary>
    /// Az. di Credito  (INPUT UTEN TE)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_versazcr { get; set; }

    /// <summary>
    /// Cod. Dipendenza  (INPUT UTENTE)
    /// </summary>
    public int tb_versdipe { get; set; }

    /// <summary>
    /// Cod. Azienda di Credito  (INPUT UTENTE)
    /// </summary>
    public int tb_versazie { get; set; }

    /// <summary>
    /// Credito altre imposte (iva compensata in F24 con altri crediti di F24)  (INPUT UTENTE)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_credaimp { get; set; }

    /// <summary>
    /// Descr. credito altre imposte  (INPUT UTENTE)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descredaimp { get; set; }

    /// <summary>
    /// Iva inded. per op. esenti (pro-rata)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_totivaindes { get; set; }

    /// <summary>
    /// Acconto di dicembre scalato nella liquidazione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_acdicembre { get; set; }

    /// <summary>
    /// Iva in sospeso (non più usato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_totivsosp { get; set; }

    /// <summary>
    /// Incassi iva sosp (è una quota parte già compresa in tb_totivadov, in rel 8 era a parte! )
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_totivincs { get; set; }

    /// <summary>
    /// Iva sosp. su acquisti (non più usato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_totivsospacq { get; set; }

    /// <summary>
    /// Pagamenti iva sosp su acq.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_totivincsacq { get; set; }

    /// <summary>
    /// Prova o definitivo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_prodef { get; set; } = null!;

    /// <summary>
    /// Credito prec. compensabile utilizzato (automaticamente compilato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_crepreccomp { get; set; }

    /// <summary>
    /// obsoleto (non più gestito : calcolato al volo  da estromis in cgliqi)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_debaimp { get; set; }

    /// <summary>
    /// Credito prec.  infrann. compensabile 1.o trim utilizzato  (automaticamente compilato) &apos; fin qui rel 8.0 .....
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_crepriacomp { get; set; }

    /// <summary>
    /// Credito prec.  infrann. compensabile 2.o trim utilizzato  (automaticamente compilato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_crepriacomp2 { get; set; }

    /// <summary>
    /// Credito prec.  infrann. compensabile 3.o trim utilizzato  (automaticamente compilato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_crepriacomp3 { get; set; }

    /// <summary>
    /// data generazione  F24
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dataliq { get; set; }

    /// <summary>
    /// Credito costo art 74ter (ag. viaggio)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_crecos74t { get; set; }

    /// <summary>
    /// Credito costo beni usati regime globale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_crecosbu { get; set; }

    /// <summary>
    /// Importo rimborsi (annuali) (INPUT UTENTE)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_rimbann { get; set; }

    /// <summary>
    /// Importo rimborsi (infraannuali) (INPUT UTENTE)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_rimbinfan { get; set; }

    /// <summary>
    /// Crediti imposta speciali (INPUT UTENTE: entra nei calcoli prima degli interessi... (andrebbe forse meglio in estromis))
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_creimpsp { get; set; }

    /// <summary>
    /// Tipo saldo iva del periodo : V=versato C=credito D=debito (inf al minimo versabile)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoimp { get; set; } = null!;

    /// <summary>
    /// Cod tributo per il versamento (ins. al momento della gen.  F24)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_codtrib { get; set; }

    /// <summary>
    /// Solo informativo per stampa di liquidazione per attività: iva stampata su registri nel periodo di liquidazione ma non di competenza
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_ivanoregsiliqi { get; set; }

    /// <summary>
    /// Solo informativo per stampa di liquidazione per attività: iva non stampata su registri nel periodo di liquidazione ma di competenza
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_ivasiregnoliqi { get; set; }

    /// <summary>
    /// Imposta dovuta su vendite, senza tener conto dei movimenti su cui non vanno calcolati gli interessi per trimestrali
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_totivadovnoint { get; set; }

    /// <summary>
    /// Imposta deducibile su acquisti, senza tener conto dei movimenti su cui non vanno calcolati gli interessi per trimestrali
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_totivadednoint { get; set; }

    /// <summary>
    /// Debito non versato liquid. precedenti (deriva da estromis)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_debnoverslp { get; set; }

    /// <summary>
    /// Credito per eccess. versamento  liquid. precedenti (deriva da estromis)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_credeccvlp { get; set; }

    /// <summary>
    /// Imponibile corrispettivi ventilati (per comunic. annuale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_imponcorvent { get; set; }

    /// <summary>
    /// Imposta corrispettivi ventilati (per ri- liquidazione annuale dei corr. in ventil.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_imposcorvent { get; set; }

    /// <summary>
    /// Differenza tra iva da ventilaz. corr. rilevata durante l&apos;anno e ricalcolo in liquid. annuale (compilato solo su tb_lipemese = 14)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_ivadiffvent { get; set; }

    /// <summary>
    /// Aliquota iva non ded per op. esenti (pro-rata) (quella definitiva dell&apos;anno) (compilato solo su tb_lipemese = 14)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliqesendef { get; set; }

    /// <summary>
    /// Iva inded. per op. esenti (pro-rata) rilevata durante l&apos;anno (compilato solo su tb_lipemese = 14)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_totivaindesprec { get; set; }

    /// <summary>
    /// 74ter: base imponibile al netto (cioè già detratto) il credito di costo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_74tbaselorda { get; set; }

    /// <summary>
    /// 74ter: imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_74timponib { get; set; }

    /// <summary>
    /// 74ter: iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_74timposta { get; set; }

    /// <summary>
    /// da rielaborare nella prossima liq. iva , se in prova
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_darielab { get; set; } = null!;

    /// <summary>
    /// Numero record tabella movimenti F24 (div. da zero se gen. in F24 Business)
    /// </summary>
    public int tb_f24progr { get; set; }

    /// <summary>
    /// IVA vendite di tipo split payment
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_ivaautoue { get; set; }

    /// <summary>
    /// IMPONIBILE IVA vendite di tipo split payment
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_fill1val { get; set; }

    /// <summary>
    /// futuro utilizzo &apos; da bus15/2010 NON ANCORA GESTITO
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_fill2val { get; set; }

    /// <summary>
    /// futuro utilizzo &apos; da bus15/2010 NON ANCORA GESTITO
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_fill3val { get; set; }

    /// <summary>
    /// IVA acquisti di tipo split payment
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_ivasplitacq { get; set; }

    /// <summary>
    /// IMPONIBILE acquisti di tipo split payment
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_impivasplitacq { get; set; }

    /// <summary>
    /// Credito auto UE (INPUT UTENTE)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_credautoue { get; set; }
}
