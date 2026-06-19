using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi contratto
/// </summary>
[PrimaryKey("tb_codnntc", "codditt")]
[Table("tabnntc")]
public partial class tabnntc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod contratto
    /// </summary>
    [Key]
    public short tb_codnntc { get; set; }

    /// <summary>
    /// descr. contratto
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_desnntc { get; set; }

    /// <summary>
    /// Tipo : riv. / utente finale (R/U) (eliminare) (NTS)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoc { get; set; } = null!;

    /// <summary>
    /// cod. canale
    /// </summary>
    public short tb_codcana { get; set; }

    /// <summary>
    /// Durata contratto (rif. valore canone)  A=anno S=semestre Q=quadrinestre T=trimestre B=Bimestre M=mese (da proporre)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_durata { get; set; } = null!;

    /// <summary>
    /// Fatturare i ratei nel 1.o periodo ? S/N (da proporre)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_fatratei { get; set; } = null!;

    /// <summary>
    /// Bonus canoni variabili  A=anno S=semestre Q=quadrinestre T=trimestre B=Bimestre M=mese (NTS)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_bca { get; set; } = null!;

    /// <summary>
    /// rivalutaz. autom. canoni S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_rivalcan { get; set; } = null!;

    /// <summary>
    /// Perc. rivalut. canoni (annuo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percriv { get; set; }

    /// <summary>
    /// cod tipologia per campi speciali contratto (da proporre)
    /// </summary>
    public short tb_acodtipa { get; set; }

    /// <summary>
    /// Tipo determinaz. canoni : S/A (S=sintetico, sulla testata, A=sulle righe, M=anal. con fatt. sintetica) (da proporre)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tpdetcan { get; set; } = null!;

    /// <summary>
    /// Giorni disdetta
    /// </summary>
    public short tb_ggdisd { get; set; }

    /// <summary>
    /// Note (/SLA)
    /// </summary>
    [Unicode(false)]
    public string? tb_nntcnote { get; set; }

    /// <summary>
    /// cod. tipo SLA
    /// </summary>
    public short tb_codtsla { get; set; }

    /// <summary>
    /// Tipo servizio  : N/A (N=noleggio, A=assistenza tecnica)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_assnol { get; set; } = null!;

    /// <summary>
    /// Gestione costo per contatore S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gescontat { get; set; } = null!;

    /// <summary>
    /// cod. tipo chiamata di default
    /// </summary>
    public short tb_codtchi { get; set; }

    /// <summary>
    /// cod articolo del canone (assistenza o noleggio)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_cartcanas { get; set; }

    /// <summary>
    /// Attivo (C) o Passivo (F) ; contratto  cliente / fornitore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_clifor { get; set; } = null!;

    /// <summary>
    /// testo riga mm_descr della fattura di canone prima riga
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_testofaca1 { get; set; }

    /// <summary>
    /// testo riga mm_note della fattura di canone prima riga
    /// </summary>
    [Unicode(false)]
    public string? tb_testofaca1n { get; set; }

    /// <summary>
    /// testo riga mm_descr della fattura di canone riga articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_testofaca2 { get; set; }

    /// <summary>
    /// testo riga mm_note della fattura di canone riga articolo
    /// </summary>
    [Unicode(false)]
    public string? tb_testofaca2n { get; set; }

    /// <summary>
    /// testo riga mm_descr della fattura di canone riga contatore
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_testofaca3 { get; set; }

    /// <summary>
    /// testo riga mm_note della fattura di canone riga contatore
    /// </summary>
    [Unicode(false)]
    public string? tb_testofaca3n { get; set; }

    /// <summary>
    /// Durata in mesi del contratto multimese
    /// </summary>
    public short tb_nmultimese { get; set; }
}
