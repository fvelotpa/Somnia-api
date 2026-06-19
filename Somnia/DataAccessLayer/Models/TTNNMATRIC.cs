using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("rl_codart", "rl_matric", "codditt", "instid")]
[Table("TTNNMATRICS")]
public partial class TTNNMATRIC
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod articolo del prodotto
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string rl_codart { get; set; } = null!;

    /// <summary>
    /// matricola/rilascio
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string rl_matric { get; set; } = null!;

    /// <summary>
    /// qta (def. = 1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rl_quant { get; set; }

    /// <summary>
    /// codice cliente
    /// </summary>
    public int rl_conto { get; set; }

    /// <summary>
    /// cod. indirizzo/ubicazione/installazione del prodotto
    /// </summary>
    public int rl_coddest { get; set; }

    /// <summary>
    /// data rilascio  / data installazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_dtrilascio { get; set; }

    /// <summary>
    /// data ultima attibvità manutenzione 1
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_datman1 { get; set; }

    /// <summary>
    /// data ultima attibvità manutenzione 2
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_datman2 { get; set; }

    /// <summary>
    /// Cod tipologia per campi speciali matricola (?)
    /// </summary>
    public short rl_codtipa { get; set; }

    /// <summary>
    /// cod. incaricato assistenza (organig)
    /// </summary>
    public int rl_incarass { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? rl_note { get; set; }

    /// <summary>
    /// data ultima operazione di modifica/inserimento (agg in automatico al salvataggio)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rl_ultagg { get; set; }

    /// <summary>
    /// nome operatore ultimo
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string rl_opnome { get; set; } = null!;

    /// <summary>
    /// selezionato in griglia s/n
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rl_flsel { get; set; } = null!;

    /// <summary>
    /// Descrizione articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? rl_descr { get; set; }

    /// <summary>
    /// Descrizione conto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? rl_descr1 { get; set; }

    /// <summary>
    /// Descrizione destinazione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? rl_nomdest { get; set; }

    /// <summary>
    /// Matricola produttore
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? rl_matrprod { get; set; }

    /// <summary>
    /// Numero contatori (tra 0 e 4)
    /// </summary>
    public short rl_numcont { get; set; }

    /// <summary>
    /// data acquisto da fornitore (per le garanzie?) &apos; fin qui rel 12
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_dtacqf { get; set; }

    /// <summary>
    /// status matricola Blank=in uso A=disinstallata B=persa C=In uso no serv. D=Altro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rl_status { get; set; } = null!;

    /// <summary>
    /// Tipo matricola P=principale A=accessorio B=...(B non usato per ora )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rl_tipomatr { get; set; } = null!;

    /// <summary>
    /// cod articolo princip.- di riferimento (signif. solo per i tipi A=accessori; se P è =a rl_codart)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? rl_codartp { get; set; }

    /// <summary>
    /// matricola princip.- di riferimento (signif. solo per i tipi A=accessori ;  se P è =a rl_matric)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? rl_matricp { get; set; }

    /// <summary>
    /// data disinstallazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rl_dtdisin { get; set; }

    /// <summary>
    /// Descrizione articolo padrea (per evitare unboundcolumnfetch)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? rl_descrp { get; set; }
}
