using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("qco_numcontr", "codditt")]
[Table("nqcontra")]
public partial class nqcontra
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero contratto
    /// </summary>
    [Key]
    public int qco_numcontr { get; set; }

    /// <summary>
    /// cod. cliente/fornitore a cui fatturare i canoni
    /// </summary>
    public int qco_conto { get; set; }

    /// <summary>
    /// revisione corrente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qco_revcorr { get; set; }

    /// <summary>
    /// revisione futura
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qco_revfutura { get; set; }

    /// <summary>
    /// data entrata in vigore revisione corrente
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime qco_datacorr { get; set; }

    /// <summary>
    /// cod. tipo contratto
    /// </summary>
    public int qco_codnntc { get; set; }

    /// <summary>
    /// tipo : R=rivenditore, U=utente finale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qco_tipoc { get; set; } = null!;

    /// <summary>
    /// cod canale (es. ut.finali/rivenditori/ecc)
    /// </summary>
    public short qco_codcana { get; set; }

    /// <summary>
    /// note varie (quelle del tab note/corsi)
    /// </summary>
    [Unicode(false)]
    public string? qco_note { get; set; }

    /// <summary>
    /// Stato contratto C=in corso, S=sospeso, D=disdettato A=in corso di attivazione Z=scaduto X=sostituito Y=Deleted logico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qco_status { get; set; } = null!;

    /// <summary>
    /// data stipula contratto
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qco_datastip { get; set; }

    /// <summary>
    /// Assistenza bloccata S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qco_assbloc { get; set; } = null!;

    /// <summary>
    /// Fornitura bloccata S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qco_fornbloc { get; set; } = null!;

    /// <summary>
    /// Esistenza di personalizzazioni S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qco_personal { get; set; } = null!;

    /// <summary>
    /// Tipo di certificazione (N=No certify,C=certify,S=Silver,G=Gold,P=Platinum)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qco_tipocertif { get; set; } = null!;

    /// <summary>
    /// data scadenza del contratto (finale)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qco_datascan { get; set; }

    /// <summary>
    /// data ricezione disdetta (solo se disdettato)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qco_datdisdric { get; set; }

    /// <summary>
    /// data decorrenza disdetta (solo se disdettato)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qco_datdisd { get; set; }

    /// <summary>
    /// Data massima per recesso contratto (=per disdetta)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qco_dtmaxd { get; set; }

    /// <summary>
    /// note per assistenza (prima era nnc_comuniz)
    /// </summary>
    [Unicode(false)]
    public string? qco_noteass { get; set; }

    /// <summary>
    /// Visualizzare le note come avviso(WSS)  ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qco_visnote { get; set; } = null!;
}
