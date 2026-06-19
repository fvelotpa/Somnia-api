using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// quesiti (ss)
/// </summary>
[PrimaryKey("qs_progr", "codditt")]
public partial class ssque
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo del quesito
    /// </summary>
    [Key]
    public int qs_progr { get; set; }

    /// <summary>
    /// nome operatore (operat) che ha inserito il quesito
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? qs_opnome { get; set; }

    /// <summary>
    /// cod. organig di chi ha inserito il quesito
    /// </summary>
    public int qs_codorga { get; set; }

    /// <summary>
    /// cod. cliente (cod. del partner, oppure del uf, 0=se quesito INTERNO)
    /// </summary>
    public int? qs_conto { get; set; }

    /// <summary>
    /// id del contratto di supporto
    /// </summary>
    public int qs_numcontr { get; set; }

    /// <summary>
    /// nome operatore (operat) che ha in carico il quesito (l&apos;ultimo, in quel momento)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? qs_opnomeinc { get; set; }

    /// <summary>
    /// cod. organig di chi ha in carico il quesito (sarà op. nts )
    /// </summary>
    public int qs_codorgainc { get; set; }

    /// <summary>
    /// data inserim./apertura
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime qs_datins { get; set; }

    /// <summary>
    /// ora ins. (hh,dd)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qs_orains { get; set; }

    /// <summary>
    /// data chiusura
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qs_datchiu { get; set; }

    /// <summary>
    /// ora chius (hh,dd)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qs_orachiu { get; set; }

    /// <summary>
    /// data scad (entro quando devo intervenire/chiamare)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qs_datscad { get; set; }

    /// <summary>
    /// ora scad (hh,dd)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qs_orascad { get; set; }

    /// <summary>
    /// provenienza chiamata : Web o Telefonica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qs_proven { get; set; } = null!;

    /// <summary>
    /// priorità : 1= media/normale , 2= alta (inizialmente un check box)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qs_prior { get; set; }

    /// <summary>
    /// num. telefono per le chiamate ad alta priorità
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? qs_telef { get; set; }

    /// <summary>
    /// Cod. prodotto
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string qs_codsspr { get; set; } = null!;

    /// <summary>
    /// id release (non obbl)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string qs_codssre { get; set; } = null!;

    /// <summary>
    /// id sottorelease (es. SP1 ) (non obbl)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string qs_codsssr { get; set; } = null!;

    /// <summary>
    /// cod. area applicativa (obblig, combo)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string qs_codssaa { get; set; } = null!;

    /// <summary>
    /// cod. modulo (non obblig)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string qs_codssmo { get; set; } = null!;

    /// <summary>
    /// Nome del programma (o voce di menù) (testo libero, al momento)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? qs_nomprog { get; set; }

    /// <summary>
    /// Descrizione estesa del problema quesito
    /// </summary>
    [Unicode(false)]
    public string qs_desques { get; set; } = null!;

    /// <summary>
    /// Descrizone breve/titolo del quesito
    /// </summary>
    [Unicode(false)]
    public string? qs_destito { get; set; }

    /// <summary>
    /// Tipo visibilità : P=pubblico X=privato O=obsoleto (per def privato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qs_visibil { get; set; } = null!;

    /// <summary>
    /// Status : N=non assegnate A=in attesa R=rinviate C=chiuse (N, A, R = aperte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qs_status { get; set; } = null!;

    /// <summary>
    /// tipo cliente : origine P=partner U=ut. finale I=interna
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qs_tipocli { get; set; } = null!;

    /// <summary>
    /// id del pacchetto incident (prepagato), per le chiamate ad alta priorità -&gt; NNPREPAG
    /// </summary>
    public int qs_idpackinc { get; set; }

    /// <summary>
    /// Cod Organig per risposta (0=se quesito INTERNO)
    /// </summary>
    public int qs_codorgar { get; set; }

    /// <summary>
    /// tipo bug: &apos; &apos;=Nessuno Q=da qualificare C=da correggere T=corretto da testare R=risolto A=annullato I=Attività interna
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qs_tipobug { get; set; } = null!;

    /// <summary>
    /// data ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime qs_datultagg { get; set; }

    /// <summary>
    /// riferimento email del quesito (per utf)
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? qs_email { get; set; }
}
