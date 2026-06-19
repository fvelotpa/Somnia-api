using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Contratti (NTS CRM) (sia riv che u.f.)
/// </summary>
[PrimaryKey("nnc_numcontr", "codditt")]
[Table("nncontra")]
public partial class nncontra
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero contratto
    /// </summary>
    [Key]
    public int nnc_numcontr { get; set; }

    /// <summary>
    /// check Kit sul parco
    /// </summary>
    public int nnc_commeca { get; set; }

    /// <summary>
    /// cod. cliente/fornitore a cui fatturare i canoni
    /// </summary>
    public int nnc_conto { get; set; }

    /// <summary>
    /// cod. destinazione/indirizzo/ubicazione (esposto ma non usato)
    /// </summary>
    public int nnc_coddest { get; set; }

    /// <summary>
    /// cod. tipo contratto
    /// </summary>
    public int nnc_codnntc { get; set; }

    /// <summary>
    /// tipo : R=rivenditore, U=utente finale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_tipoc { get; set; } = null!;

    /// <summary>
    /// cod canale (es. ut.finali/rivenditori/ecc)
    /// </summary>
    public short nnc_codcana { get; set; }

    /// <summary>
    /// cod tipologia per campi speciali contratto
    /// </summary>
    public short nnc_codtipa { get; set; }

    /// <summary>
    /// note varie
    /// </summary>
    [Unicode(false)]
    public string? nnc_note { get; set; }

    /// <summary>
    /// Ha aderito al Business NET Frame start-up ?  ( ex impegno di zona)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_impzona { get; set; } = null!;

    /// <summary>
    /// elenco comuni della zona
    /// </summary>
    [Unicode(false)]
    public string? nnc_comuniz { get; set; }

    /// <summary>
    /// Periodo fatt. canone. :  mese, bimestre, trimestre, quadrim(R) , semestre (U), anno
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_periodfc { get; set; } = null!;

    /// <summary>
    /// cod. pagamento canone
    /// </summary>
    public short nnc_codpafc { get; set; }

    /// <summary>
    /// cod. pagamento pacchetti-licenze
    /// </summary>
    public short nnc_codpapa { get; set; }

    /// <summary>
    /// Stato contratto C=in corso, S=sospeso, D=disdettato A=in corso di attivazione Z=scaduto X=sostituito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_status { get; set; } = null!;

    /// <summary>
    /// data stipula contratto
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnc_datastip { get; set; }

    /// <summary>
    /// data decorrenza nel 1.o anno
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnc_datadec1 { get; set; }

    /// <summary>
    /// data decorrenza attuale del canone
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnc_datadec { get; set; }

    /// <summary>
    /// data scadenza ( attuale del canone)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnc_datascad { get; set; }

    /// <summary>
    /// data disdetta (solo se disdettato)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnc_datdisd { get; set; }

    /// <summary>
    /// Data massima per recesso contratto (=per disdetta)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnc_dtmaxd { get; set; }

    /// <summary>
    /// anno del periodo corrente
    /// </summary>
    public short nnc_annocorr { get; set; }

    /// <summary>
    /// periodo del periodo corrente (es. 2 = secondo trimestre, se durata contratto trimetsrale; se anno sempre 1)
    /// </summary>
    public short nnc_percorr { get; set; }

    /// <summary>
    /// canone base del periodo  in corso
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnc_canoneac { get; set; }

    /// <summary>
    /// canone base del periodo prossimo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnc_canonead { get; set; }

    /// <summary>
    /// canone base del periodo prossimo + 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnc_canoneae { get; set; }

    /// <summary>
    /// canone base del periodo prossimo + 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnc_canoneaf { get; set; }

    /// <summary>
    /// canone base del periodo precedente + 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnc_canoneao { get; set; }

    /// <summary>
    /// canone base del periodo precedente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnc_canoneap { get; set; }

    /// <summary>
    /// check Kit
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_perccan { get; set; }

    /// <summary>
    /// importo forfettario unitario licenze (parco concorrente ) (caso 1 euro Genesys)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnc_imppac { get; set; }

    /// <summary>
    /// sconto su licenze  nuove install. business easy (100=forfettizzato nel canone base)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_scontopac { get; set; }

    /// <summary>
    /// sconto su canoni variabilii nuove install. business easy (100=forfettizzato nel canone base)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_scontocan { get; set; }

    /// <summary>
    /// Importo Kit manuali + CD
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnc_impcan { get; set; }

    /// <summary>
    /// adesione pacchetto DK/DWE/EM  S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_prepag { get; set; } = null!;

    /// <summary>
    /// descr. del pacchetto prepagato
    /// </summary>
    [Unicode(false)]
    public string? nnc_desppag { get; set; }

    /// <summary>
    /// Valore del pacchetto prepagato (a prezzi listino solo licenze, nuove e parco concorrente) anno in corso
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnc_valprep { get; set; }

    /// <summary>
    /// sconto canone moduli sorgenti developer pregresso nts
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_scontopreg { get; set; }

    /// <summary>
    /// sconto canoni pregresso nts (partner, partenr integrator e developer solo moduli non acq. in sorgente)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_sccanpreg { get; set; }

    /// <summary>
    /// gestione particolare del parco S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_gepartp { get; set; } = null!;

    /// <summary>
    /// sconto su licenze  parco (condiz. part. parco) (100=forfettizzato nel canone base)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_scopacpa { get; set; }

    /// <summary>
    /// sconto su canoni variabili parco (condiz. part. parco) (100=forfettizzato nel canone base)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_scocanpa { get; set; }

    /// <summary>
    /// condizioni fornitura corsi (P=tutti a pag., 2=a pag. dal 2.o liv. in su, 3 = a pag. dal 2.o liv in su solo prima partec. G=gratuiti tutti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_condcorsi { get; set; } = null!;

    /// <summary>
    /// Importo Kit manuali + CD su parco
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnc_giafatac { get; set; }

    /// <summary>
    /// nuovo numero contratto (per i contratti sostituiti)
    /// </summary>
    public int nnc_newcontr { get; set; }

    /// <summary>
    /// importo forfettario unitario licenze moduli sorgenti pregressi dev (caso 180 euro di zuffellato/teal memores)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnc_valbonus { get; set; }

    /// <summary>
    /// cod. pag. canoni pregresso
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_scbonus { get; set; }

    /// <summary>
    /// cod. pagamento canoni variabili
    /// </summary>
    public short nnc_codpacv { get; set; }

    /// <summary>
    /// cod. agente
    /// </summary>
    public short nnc_codcage { get; set; }

    /// <summary>
    /// Valore del pacchetto prepagato (a prezzi listino solo licenze) anno porssimo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnc_valprepad { get; set; }

    /// <summary>
    /// Valore del pacchetto prepagato (a prezzi listino solo licenze) anno prossimo + 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnc_valprepae { get; set; }

    /// <summary>
    /// calcola rateo del canone base nel primo periodo S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_calcrat1p { get; set; } = null!;

    /// <summary>
    /// coindiz. fornitura corsi (descrittivo)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnc_condcorsix { get; set; }

    /// <summary>
    /// canone per.  in corso , descrizione / composizione
    /// </summary>
    [Unicode(false)]
    public string? nnc_canoneacx { get; set; }

    /// <summary>
    /// canone per. prossimo , descrizione / composizione
    /// </summary>
    [Unicode(false)]
    public string? nnc_canoneadx { get; set; }

    /// <summary>
    /// canone per. prossimo +1 , descrizione / composizione
    /// </summary>
    [Unicode(false)]
    public string? nnc_canoneaex { get; set; }

    /// <summary>
    /// fatturare canoni variabili pregressi NTS alle solite scadenze S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_fattcvpss { get; set; } = null!;

    /// <summary>
    /// importo canoni varibili pregressi nts (da fatturare a parte, caso Stima)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal nnc_impcvp { get; set; }

    /// <summary>
    /// sconto su licenze  nuove install. business excl (100=forfettizzato nel canone base)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_scontopacex { get; set; }

    /// <summary>
    /// sconto su canoni variabilii nuove install. business excl (100=forfettizzato nel canone base)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_scontocanex { get; set; }

    /// <summary>
    /// sconto su licenze  moduli nuovo gruppo attributi (100=forfettizzato nel canone base)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_scontopacwb { get; set; }

    /// <summary>
    /// sconto su canoni variabilii moduli nuovo gruppo attributi (100=forfettizzato nel canone base)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_scontocanwb { get; set; }

    /// <summary>
    /// Descriz. in fattura canone base
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnc_descanf { get; set; }

    /// <summary>
    /// sconto su licenze  nuove install. business excl moduli sorgenti pregressi dev (100=forfettizzato nel canone base)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_scontopacss { get; set; }

    /// <summary>
    /// sconto su canoni variabilii nuove install. business excl moduli sorg. pregressi dev (100=forfettizzato nel canone base)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_scontocanss { get; set; }

    /// <summary>
    /// data congelamento pregresso
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnc_datapreg { get; set; }

    /// <summary>
    /// Assistenza bloccata S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_assbloc { get; set; } = null!;

    /// <summary>
    /// Fornitura bloccata S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_fornbloc { get; set; } = null!;

    /// <summary>
    /// Esistenza di personalizzazioni S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_personal { get; set; } = null!;

    /// <summary>
    /// Ha aderito al Business NET Frame  ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_adesbnf { get; set; } = null!;

    /// <summary>
    /// sconto su licenze modulo  business net frame
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_scbnfpac { get; set; }

    /// <summary>
    /// sconto su canoni modulo business net frame
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_scbnfcan { get; set; }

    /// <summary>
    /// sconto pacchetto DK/DWE/EM su licenze
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_scalt1pac { get; set; }

    /// <summary>
    /// sconto pacchetto DK/DWE/EM su canoni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnc_scalt1can { get; set; }

    /// <summary>
    /// Tipo di certificazione (N=No certify,C=certify,S=Silver,G=Gold,P=Platinum)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_tipocertif { get; set; } = null!;

    /// <summary>
    /// Visualizzare le note come avviso(WSS)  ?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnc_visnote { get; set; } = null!;
}
