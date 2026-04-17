using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Encrypt;
using SunExpert.Framework.Enum;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public List<HmnWorkerCE> HmnWorkerCEByList(string workername, byte typepayroll)
        {

            List<HmnWorkerCE> list = new List<HmnWorkerCE>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnWorkerCEByList(workername, typepayroll);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<HmnWorkerCE> HmnWorkerCEBirthdayTodayMail(HmnWorkerCE obj)
        {

            List<HmnWorkerCE> list = new List<HmnWorkerCE>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnWorkerCEBirthdayTodayMail(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<string> HmnWorkerCE_BirthdayEmailsToPstID(int PstID,int WkrID)
        {

            List<string> list = new List<string>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnWorkerCE_BirthdayEmailsToPstID(PstID,WkrID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public DataTable HmnWorkerCEEmployeeBirthday(HmnWorkerCE obj)
        {

            DataTable list;
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnWorkerCEEmployeeBirthday(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public DataTableAdapter HmnWorkerByPagination(DataTableRequest dtr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnWorkerByPagination(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public HmnWorkertCE HmnWorkertByNtpID(int NtpID)
        {
            HmnWorkertCE dta = new HmnWorkertCE();

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.HumanResourceRepository.HmnWorkertByNtpID(NtpID);

                    if (dta != null)
                    {
                        var lastAgreement = uow.Query<HmnAgreement>()
                        .Where(x => x.WkrID == dta.WkrID && x.SecStatus == 1)
                        .OrderByDescending(x => x.AgtID)
                        .FirstOrDefault();

                        if (lastAgreement != null)
                        {
                            if (dta.AgreementCE == null)
                            {
                                dta.AgreementCE = new HmnAgreementCE();
                            }

                            dta.AgreementCE.AgtID = lastAgreement.AgtID;
                        }

                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }

        public string BankAccountCorrelative()
        {
            string dta = "";

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.HumanResourceRepository.BankAccountCorrelative();                    
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }


        #region GenWorkert
        public int HmnWorkert_Save(HmnWorkert wkr, int usrCreate)
        {
            //wkr.UsrCreateID = usrCreate;
            //wkr.UsrUpdateID = usrCreate;

            ValidateWorker(wkr);
            //wkr.Agreement.First().AgtSalary = Encrypter.Encrypt(wkr.Agreement.First().AgtSalary);
            //wkr.Agreement.First().AgreementMovemts.Last().AmsSalary = Encrypter.Encrypt(wkr.Agreement.First().AgreementMovemts.Last().AmsSalary);
            //using var uow = GetUoWInstance();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (wkr.WkrID == 0)
                        uow.Add<HmnWorkert>(wkr);
                    else
                    {
                        var Agrement = wkr.Agreement.First();
                        

                        var lastMovement = uow.Query<HmnAgreementMovemts>()
                          .Where(x => x.WkrID == wkr.WkrID && x.SecStatus == 1 && x.AmsStatus == 1)// x.AgtID == Agrement.AgtID)
                          .OrderByDescending(x => x.AmsID)
                          .FirstOrDefault();

                        foreach (var newMovement in wkr.Agreement.First().AgreementMovemts.ToList())
                        {

                            //if (agrement.agtrenovation == 1)
                            //{
                            //    agrement.agtid = 0;
                            //    newmovement.agtid = 0;
                            //}

                            if (newMovement.AmsID == 0) // Movimiento nuevo
                            {
                                // Verifica si el nuevo movimiento es idéntico al último activo
                                if (lastMovement != null && (AreMovementsEqual(newMovement, lastMovement) || newMovement.TypeAms == 4))
                                {
                                    var id = lastMovement.AmsID;
                                    newMovement.AmsID = id;
                                    newMovement.UsrUpdateID = usrCreate;
                                    newMovement.AmsStartDateMovement    = lastMovement.AmsStartDateMovement;
                                    newMovement.AmsEndDateMovement      = lastMovement.AmsEndDateMovement;
                                    if (newMovement.TypeAms == 4)
                                    {
                                        newMovement.AmsStartDateMovement = null;
                                        newMovement.AmsEndDateMovement = Agrement.AgtTerminationDate;
                                        newMovement.TypeAms = null;
                                        Agrement.AgtStatus = 2;
                                    }
                                    //lastMovement = newMovement;
                                    //lastMovement.AmsID = id;
                                    //lastMovement.UsrUpdateID = usrCreate;                                  
                                    uow.ChangeState(lastMovement, EFEntityState.Detached);
                                    //Agrement.AgreementMovemts.Remove(newMovement);

                                    continue; // No crear un registro nuevo si no hay cambios
                                }

                                // Actualiza el último movimiento activo para que quede inactivo
                                if (lastMovement != null)
                                {
                                    lastMovement.AmsStatus = 0;
                                    lastMovement.UsrUpdateID = usrCreate;

                                    switch (newMovement.TypeAms)
                                    {
                                        case 1: // Renovation
                                            newMovement.AmsStartDateMovement    = Agrement.AgtBeginDate;
                                            newMovement.AmsEndDateMovement      = Agrement.AgtEndDate;
                                            lastMovement.AmsEndDateMovement     = newMovement.AmsStartDateMovement.Value.AddDays(-1);
                                            break;
                                        case 2: //Modificación                                            
                                            //newMovement.AmsStartDateMovement    = Agrement.AgtBeginDate; 
                                            newMovement.AmsEndDateMovement      = Agrement.AgtEndDate; 
                                            lastMovement.AmsEndDateMovement     = newMovement.AmsStartDateMovement.Value.AddDays(-1);
                                            break;
                                        case 3: //Origen
                                            newMovement.AmsStartDateMovement    = Agrement.AgtBeginDate;
                                            newMovement.AmsEndDateMovement      = Agrement.AgtEndDate;
                                            lastMovement.AmsEndDateMovement     = newMovement.AmsStartDateMovement.Value.AddDays(-1);
                                            break;
                                        case 4: //Cese
                                            newMovement.AmsStartDateMovement    = Agrement.AgtTerminationDate;
                                            newMovement.AmsEndDateMovement      = null;
                                            lastMovement.AmsEndDateMovement     = newMovement.AmsStartDateMovement.Value.AddDays(-1);
                                            break;
                                        case 5: //Ampliación
                                            newMovement.AmsStartDateMovement    = lastMovement.AmsEndDate.Value.AddDays(+1);
                                            newMovement.AmsEndDateMovement      = Agrement.AgtEndDate;
                                            lastMovement.AmsEndDateMovement     = lastMovement.AmsEndDate;//newMovement.AmsStartDateMovement.Value.AddDays(-1);
                                            break;
                                    }
                                                               

                                    //if(newMovement.TypeAms == 5)
                                    //{
                                    //    newMovement.AmsStartDateMovement = Agrement.AgtTerminationDate;
                                    //    newMovement.AmsEndDateMovement = null;
                                    //}
                                    //if (Agrement.AgtID != 0 && Agrement.AgtTerminationDate == null)
                                    //{ 
                                    //    lastMovement.AmsEndDateMovement = newMovement.AmsStartDateMovement.Value.AddDays(-1);
                                    //    newMovement.AmsEndDateMovement  = Agrement.AgtEndDate;//Agrement.AgreementMovemts.First().AmsEndDate;
                                    //}
                                    //else
                                    //{
                                    //    newMovement.AmsStartDateMovement  = Agrement.AgtTerminationDate;
                                    //    newMovement.AmsEndDateMovement    = null;
                                    //}
                                   
                                }

                                // Agrega el nuevo movimiento con el estado activo
                                newMovement.SecStatus = 1;                               
                                //uow.ChangeState(newMovement, EFEntityState.Added);
                            }
                            else
                            {
                                uow.ChangeState(newMovement, EFEntityState.Modified);
                            }
                        }
                        //ManageAgreemnets(uow, wkr.Agreement);
                        //ManageHealths(uow, wkr.Health);
                        //ManagePensions(uow, wkr.Pension);
                        if (wkr.BankAccount != null)
                        {
                            ManageBankAccounts(uow, wkr.BankAccount);
                        }
                          
                        uow.Attach<HmnWorkert>(wkr);                      
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    //throw ex.GetBaseException().Message;
                    throw new InvalidOperationException($"Error al guardar el trabajador {wkr.WkrID}", ex);
                }
            }

            return wkr.Agreement.First().AgtID;
        }

        private bool AreMovementsEqual(HmnAgreementMovemts newMovement, HmnAgreementMovemts lastMovement)
        {
            string newSalary    = string.IsNullOrEmpty(newMovement.AmsSalary) ?  ""   : Encrypter.DecryptD(newMovement.AmsSalary);
            string lastSalary   = string.IsNullOrEmpty(lastMovement.AmsSalary) ? ""   : Encrypter.DecryptD(lastMovement.AmsSalary);


            return
                   newMovement.AmsChildrenQuantity  == lastMovement.AmsChildrenQuantity             && // Reemplaza Field1, Field2... con los campos reales
                   //newMovement.TypeAms              == lastMovement.TypeAms                         &&
                   newMovement.AgtID                == lastMovement.AgtID                           &&
                   newMovement.AmsBeginDate         == lastMovement.AmsBeginDate                    &&
                   newMovement.AmsEndDate           == lastMovement.AmsEndDate                      &&
                   newMovement.AmsTerminationDate   == lastMovement.AmsTerminationDate              &&
                   newMovement.AmsMaximunDay        == lastMovement.AmsMaximunDay                   &&
                   newSalary == lastSalary &&  // Comparación después de la verificación
                   newMovement.AmsAdmissionDate     == lastMovement.AmsAdmissionDate                &&
                   newMovement.AmsStatus            == lastMovement.AmsStatus                       &&
                   newMovement.TypePayroll          == lastMovement.TypePayroll                     &&
                   newMovement.AreID                == lastMovement.AreID                           &&
                   newMovement.CceID                == lastMovement.CceID                           &&
                   newMovement.TypeCategory         == lastMovement.TypeCategory                    &&
                   newMovement.CmpID                == lastMovement.CmpID                           &&
                   //newMovement.GngID                == lastMovement.GngID                           &&
                   newMovement.BslID                == lastMovement.BslID                           &&
                   newMovement.TypeSituation        == lastMovement.TypeSituation                   &&
                   newMovement.TypeSpecialSituation == lastMovement.TypeSpecialSituation            &&
                   newMovement.TypeCivilStatus      == lastMovement.TypeCivilStatus                 &&
                   newMovement.TypeWorker           == lastMovement.TypeWorker                      &&
                   newMovement.TypeLaborRegime      == lastMovement.TypeLaborRegime                 &&
                   newMovement.TypeOccupationalCategory == lastMovement.TypeOccupationalCategory    &&
                   newMovement.LveID                == lastMovement.LveID                           &&
                   newMovement.PstID                == lastMovement.PstID                           &&
                   newMovement.AmsMonthsProbation   == lastMovement.AmsMonthsProbation              &&
                   newMovement.AmsServiceDescription == lastMovement.AmsServiceDescription          &&
                   //newMovement.PrnID                == lastMovement.PrnID                           &&
                   newMovement.TypeContract         == lastMovement.TypeContract                    &&
                   newMovement.TypeTermination      == lastMovement.TypeTermination                 &&
                   newMovement.AmsRenovation        == lastMovement.AmsRenovation                   &&
                   newMovement.TypeTurno            == lastMovement.TypeTurno                       &&
                   newMovement.AgtStatus            == lastMovement.AgtStatus                       &&
                   newMovement.SecStatus            == lastMovement.SecStatus;
        }

        private void ManageBankAccounts(IHumanResourceUoW uow, IEnumerable<HmnBankAccount> bankAccounts)
        {
            foreach (var account in bankAccounts)
            {
                var state = account.BatID == 0 ? EFEntityState.Added : EFEntityState.Modified;
                uow.ChangeState(account, state);
            }
        }


        private void ValidateWorker(HmnWorkert wkr)
        {
            if(wkr.WkrID != 0 && wkr.Agreement.First().AgtID == 0)
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    var existingAgrement = uow.Query<HmnAgreement>()
                          .FirstOrDefault(x => x.AgtStatus == 1                        
                          && x.WkrID == wkr.WkrID
                          && x.SecStatus == 1);

                    if (existingAgrement != null)
                    {
                        throw new ArgumentException($"El trabajador con ID : { wkr.NtpID } tiene un contrato activo.");
                    }             

                }
            }

            if (wkr.BankAccount != null)
            {

                if (wkr.BankAccount
                    .GroupBy(b => b.BatAccountNumber)
                    .Any(g => g.Count() > 1))
                {
                    throw new ArgumentException("No se permiten cuentas bancarias duplicadas en el mismo trabajador.");
                }

                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    foreach (var account in wkr.BankAccount)
                    {
                                            

                        var existingAccount = uow.Query<HmnBankAccount>()
                           .FirstOrDefault(x => x.BatAccountNumber == account.BatAccountNumber
                           //|| x.BatCCI == batCCI
                           && x.WkrID != wkr.WkrID
                           && x.SecStatus == 1);

                        if (existingAccount != null)
                        {
                            throw new ArgumentException($"La cuenta bancaria {account.BatAccountNumber} ya está asignada a otro trabajador.");
                        }

                        var batCCI = string.IsNullOrEmpty(account.BatCCI) ? "0" : account.BatCCI;

                        var existingAccount1 = uow.Query<HmnBankAccount>()
                           .FirstOrDefault(x => //x.BatAccountNumber == account.BatAccountNumber
                           //||
                           x.BatCCI == batCCI
                           && x.WkrID != wkr.WkrID
                           && x.SecStatus == 1);

                        if (existingAccount1 != null)
                        {
                            throw new ArgumentException($"El código de cuenta interbancaria  {account.BatCCI} ya está asignada a otro trabajador.");
                        }
                    }
                }
            }

            if (wkr.Pension != null)
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    foreach (var account in wkr.Pension)
                    {
                        var existingPension = uow.Query<HmnPension>()
                           .FirstOrDefault(x => x.CUSPP == account.CUSPP
                           && x.WkrID != wkr.WkrID
                           && x.SecStatus == 1);

                        if (existingPension != null)
                        {
                            throw new ArgumentException($"El codigo C.U.S.P.P {account.CUSPP} ya está asignada a otro trabajador.");
                        }
                    }
                }
            }

            //if (wkr.Agreement != null)
            //{
            //    using (IHumanResourceUoW uow = GetUoWInstance())
            //    {
            //        var existingAccount = uow.Query<HmnAgreement>()
            //                .FirstOrDefault(x => x.WkrID == wkr.Agreement.First().WkrID
            //                && x.AgtID != wkr.Agreement.First().AgtID
            //                && x.SecStatus == 1
            //                && x.AgtStatus == 1);

            //        if (existingAccount != null)
            //        {
            //            throw new ArgumentException($"El trabajador ya tiene un contracto activo");
            //        }

            //    }
            //}
        }

        #endregion

        #region HmnBiometricEquipment_HmnBiometricEquipmentByIP
        public bool HmnBiometricEquipment_HmnBiometricEquipmentByIP(string ip, int UsrConnect, bool isConnect)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    bool rsp = uow.HumanResourceRepository.HmnBiometricEquipment_HmnBiometricEquipmentByIP(ip, UsrConnect, isConnect);
                    return rsp;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        #endregion

        #region HmnWorkerCE_DetailByWkrID
        public HmnAdmonitionCE HmnWorkerCE_DetailByWkrID(int WkrID)
        {
            HmnAdmonitionCE dta = new HmnAdmonitionCE();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.HumanResourceRepository.HmnWorkerCE_DetailByWkrID(WkrID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        #endregion
        #region HmnWorkerCE_DetailByNtpID
        public HmnAdmonitionCE HmnWorkerCE_DetailByNtpID(int NtpID)
        {
            HmnAdmonitionCE dta = new HmnAdmonitionCE();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.HumanResourceRepository.HmnWorkerCE_DetailByNtpID(NtpID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        #endregion

        #region HmnWorkerCE_ScheduleByWkrID
        public HmnScheduleWorkerDetailCE HmnWorkerCE_ScheduleByWkrID(int WkrID)
        {
            HmnScheduleWorkerDetailCE dta = new HmnScheduleWorkerDetailCE();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.HumanResourceRepository.HmnWorkerCE_ScheduleByWkrID(WkrID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        #endregion
    }
}
