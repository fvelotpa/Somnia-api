using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "SA_SEZBIL", "SA_GRUPPO", "SA_CLASSE", "SA_MASTRO", "SA_SOTCON", "SA_SEGNOGRUPPO", "codditt")]
[Table("TSALDIC")]
public partial class TSALDIC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Sez. di bilancio 1=stato patrim. 2=conto economico 3=conti d&apos;ordine 4 = conti riepilogativi
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal SA_SEZBIL { get; set; }

    /// <summary>
    /// codice gruppo
    /// </summary>
    [Key]
    public short SA_GRUPPO { get; set; }

    /// <summary>
    /// codice classe
    /// </summary>
    [Key]
    public short SA_CLASSE { get; set; }

    /// <summary>
    /// solo parte mastro (es. i byte 4 e 5 nello standard pdc)
    /// </summary>
    [Key]
    public int SA_MASTRO { get; set; }

    /// <summary>
    /// solo parte sottoconto (ultimi 4 byte, per esempio)
    /// </summary>
    [Key]
    public int SA_SOTCON { get; set; }

    /// <summary>
    /// composto da classe più mastro (per join con tabmast, se necessario)
    /// </summary>
    public int SA_CODMAST { get; set; }

    /// <summary>
    /// composto completo ( per join con anagra, se necessario)
    /// </summary>
    public int SA_CONTO { get; set; }

    /// <summary>
    /// descr del conto, del mastro, della classe, del gruppo , della sezione (a seconda del tipo)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? SA_DESCR { get; set; }

    /// <summary>
    /// saldo periodo principale(negativo se saldo avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal SA_SALDO { get; set; }

    /// <summary>
    /// descr sezione (STATO PATRIM, ecc.) (solo per sa_gruppo=0 sa_classe=0 e sa_mastro=0)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? SA_DESSEZ { get; set; }

    /// <summary>
    /// descr. gruppo (sempre, salvo che per gruppo=0)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? SA_DESGRU { get; set; }

    /// <summary>
    /// descr. classe (sempre, salvo che per classe=0)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? SA_DESCLAS { get; set; }

    /// <summary>
    /// descr mastri (sempre, salvo che per mastro=0)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? SA_DESMAS { get; set; }

    /// <summary>
    /// S= sottoconto (e CF non in dettaglio) G=gruppo X=classe M=mastro C=cliente in dettaglio clienti F=fornitore in dettaglio fornitori
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? SA_TIPO { get; set; }

    /// <summary>
    /// segno  del saldo del gruppo, o della classe o del mastro o del sottoconto (+=dare -=avere)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string SA_SEGNOGRUPPO { get; set; } = null!;

    /// <summary>
    /// totale dare o progressivo dare (escluso saldo iniziale dare)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal SA_TOTDARE { get; set; }

    /// <summary>
    /// totale avere o progressivo avere (escluso saldo iniziale avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal SA_TOTAVERE { get; set; }

    /// <summary>
    /// saldo iniziale (negativo se saldo avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal SA_SALDIN { get; set; }

    /// <summary>
    /// saldo periodo confronto (negativo se saldo avere) (se chiamato da CGSBRT, ci va il valore deducibile , detratta inded. di ANAGPC/ANAGRA)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal SA_SALDOP { get; set; }

    /// <summary>
    /// totale dare o progressivo dare peridoo di confronto (escluso saldo iniziale dare)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal SA_TOTDAREP { get; set; }

    /// <summary>
    /// totale avere o progressivo avere peroiodo di confronto (escluso saldo iniziale avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal SA_TOTAVEREP { get; set; }

    /// <summary>
    /// saldo iniziale periodo di confronto (negativo se saldo avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal SA_SALDINP { get; set; }

    /// <summary>
    /// tot dare del ultimo mese
    /// </summary>
    [Column(TypeName = "money")]
    public decimal SA_TOTDAREM { get; set; }

    /// <summary>
    /// tot avere del ultimo mese
    /// </summary>
    [Column(TypeName = "money")]
    public decimal SA_TOTAVEREM { get; set; }

    /// <summary>
    /// % incidenza sui costi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal SA_PERCCOS { get; set; }

    /// <summary>
    /// % incidenza sui ricavi (% ind. iidd per sit. economiche/patrim, se usato da cgsbrt)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal SA_PERCRIC { get; set; }

    /// <summary>
    /// Colonna in stampa bilancio a sez. contrapp. (0=non interessa, 1=sez. opposta -; 2=dare; 3=avere) Serve per l&apos;opzione relativa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sa_colbil { get; set; } = null!;

    /// <summary>
    /// Voce Irap (0=non itenressa, else tabella genesys)
    /// </summary>
    public short sa_voceirap { get; set; }

    /// <summary>
    /// Tipo variaz. Irap (0=non interessa, 1=in aumento-; 2=in diminuz.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sa_varirap { get; set; } = null!;

    /// <summary>
    /// % variaz. Irap (se 0= 100%)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sa_pervari { get; set; }

    /// <summary>
    /// calcolo costo venduto (0=non int. 1=acq. merci 1.a 2=acq.merci 2.a 3=rim.in.1.a 4=rim.in.2.a 5=ricavi 1.a 6=ricavi 2.a)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sa_cosvend { get; set; } = null!;

    /// <summary>
    /// % inded. Imposte dirette
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sa_indiidd { get; set; }

    /// <summary>
    /// cod. p.dei conti
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string sa_codpcon { get; set; } = null!;

    /// <summary>
    /// codice gruppo (9999 se rk tot di sez.bil.)
    /// </summary>
    public short SA_GRUPPO9 { get; set; }

    /// <summary>
    /// codice classe (9999 se rk tot di gruppo)
    /// </summary>
    public short SA_CLASSE9 { get; set; }

    /// <summary>
    /// solo parte mastro (es. i byte 4 e 5 nello standard pdc) (999999999 se to. di classe)
    /// </summary>
    public int SA_MASTRO9 { get; set; }

    /// <summary>
    /// solo parte sottoconto (ultimi 4 byte, per esempio)  (999999999 se tot. di mastro)
    /// </summary>
    public int SA_SOTCON9 { get; set; }

    /// <summary>
    /// Gestione Intragruppo S/N/... (non utilizzato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sa_intragr { get; set; } = null!;

    /// <summary>
    /// % inded. IRAP
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sa_indirap { get; set; }
}
