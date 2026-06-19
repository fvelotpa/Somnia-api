using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Prepagati (CAS)
/// </summary>
[PrimaryKey("nnp_numprep", "codditt")]
[Table("nnprepag")]
public partial class nnprepag
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero prepagato
    /// </summary>
    [Key]
    public int nnp_numprep { get; set; }

    /// <summary>
    /// commessa (per colleg. a contab. analitica)
    /// </summary>
    public int nnp_commeca { get; set; }

    /// <summary>
    /// cod. cliente/fornitore a cui fatturare i canoni
    /// </summary>
    public int nnp_conto { get; set; }

    /// <summary>
    /// cod. destinazione/indirizzo/ubicazione
    /// </summary>
    public int nnp_coddest { get; set; }

    /// <summary>
    /// note varie (es. : cosa è compreso e cosa non)
    /// </summary>
    [Unicode(false)]
    public string? nnp_note { get; set; }

    /// <summary>
    /// Chiuso S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnp_chiuso { get; set; } = null!;

    /// <summary>
    /// fatturato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnp_fatturato { get; set; } = null!;

    /// <summary>
    /// Tipo prepagato S=fatturazione anticipata   N=a consuntivo, cioè solo monteore; T=ticket a valore W=pacchetto incident)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnp_fattantic { get; set; } = null!;

    /// <summary>
    /// cod. pagamento
    /// </summary>
    public short nnp_codpaga { get; set; }

    /// <summary>
    /// data stipula prepagato
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnp_datastip { get; set; }

    /// <summary>
    /// data scadenza del contratto (finale)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnp_datascan { get; set; }

    /// <summary>
    /// qualifica professionale
    /// </summary>
    public short nnp_codqpro { get; set; }

    /// <summary>
    /// prezzo un. ora
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal nnp_prezzoun { get; set; }

    /// <summary>
    /// numero ore
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnp_qtaore { get; set; }

    /// <summary>
    /// cod. agente 1
    /// </summary>
    public short nnp_codcage { get; set; }

    /// <summary>
    /// cod agente 2
    /// </summary>
    public short nnp_codcage2 { get; set; }

    /// <summary>
    /// Descr. in fattura
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnp_descanf { get; set; }

    /// <summary>
    /// servizio sospeso / bloccato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnp_assbloc { get; set; } = null!;

    /// <summary>
    /// (omissis)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnp_adddirc { get; set; } = null!;

    /// <summary>
    /// Codice Iva
    /// </summary>
    public short nnp_codiva { get; set; }

    /// <summary>
    /// Cod. Contropartita vend/acq.
    /// </summary>
    public short nnp_controp { get; set; }

    /// <summary>
    /// perc. provv
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnp_provv { get; set; }

    /// <summary>
    /// Perc. provv 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnp_provv2 { get; set; }

    /// <summary>
    /// Codice Centro (C.A.)
    /// </summary>
    public int nnp_codcena { get; set; }

    /// <summary>
    /// cod. conto di CA
    /// </summary>
    public int nnp_contocontr { get; set; }

    /// <summary>
    /// (per ora non gestito, per stampa su word, futuro)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnp_pathfile { get; set; }

    /// <summary>
    /// data ultima operazione di modifica/inserimento (agg in automatico al salvataggio)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime nnp_ultagg { get; set; }

    /// <summary>
    /// nome operatore ultimo
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string nnp_opnome { get; set; } = null!;

    /// <summary>
    /// operatore (tecnico) abituale
    /// </summary>
    public int nnp_opabit { get; set; }

    /// <summary>
    /// cod. linea famiglia (CA)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string nnp_codcfam { get; set; } = null!;

    /// <summary>
    /// cod. articolo per la fatturazione &apos;... fin qui
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string nnp_codart { get; set; } = null!;

    /// <summary>
    /// Valore ticket (per tipo = &apos;T&apos; )
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnp_valtick { get; set; }

    /// <summary>
    /// Tipologia di prepagato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnp_tipoprep { get; set; } = null!;

    /// <summary>
    /// cod. agente 3
    /// </summary>
    public short nnp_codcage3 { get; set; }

    /// <summary>
    /// cod. agente 4
    /// </summary>
    public short nnp_codcage4 { get; set; }

    /// <summary>
    /// cod. agente 5
    /// </summary>
    public short nnp_codcage5 { get; set; }

    /// <summary>
    /// Perc. provv 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnp_provv3 { get; set; }

    /// <summary>
    /// Perc. provv 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnp_provv4 { get; set; }

    /// <summary>
    /// Perc. provv 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnp_provv5 { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string nnp_subcommeca { get; set; } = null!;

    /// <summary>
    /// Chiusura ad esaurimento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnp_chiusadesaur { get; set; } = null!;
}
